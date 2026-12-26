"""Optional offline lyric recognition for the Windows Reader's original recording."""

import json
import math
import os
from pathlib import Path
import site
import sys


def cached_model(cache):
    snapshots = cache / "snapshots"
    if not snapshots.is_dir():
        return None
    candidates = []
    ref = cache / "refs" / "main"
    if ref.is_file():
        revision = ref.read_text(encoding="ascii").strip()
        if revision.isalnum():
            candidates.append(snapshots / revision)
    candidates.extend(sorted(snapshots.iterdir()))
    for folder in candidates:
        if all((folder / name).is_file() for name in ("model.bin", "tokenizer.json", "config.json")):
            return folder
    return None


def load_local_audio(path):
    import av
    import numpy as np

    rate = 16000
    pieces = []
    samples = 0
    resampler = av.AudioResampler(format="s16", layout="mono", rate=rate)
    with path.open("rb") as file, av.open(file, mode="r", options={"protocol_whitelist": "file,pipe"}) as container:
        for frame in container.decode(audio=0):
            frame.pts = None
            for output in resampler.resample(frame):
                samples += output.samples
                if samples > rate * 60 * 30:
                    return None
                pieces.append(output.to_ndarray().reshape(-1))
        for output in resampler.resample(None):
            samples += output.samples
            pieces.append(output.to_ndarray().reshape(-1))
    if samples < rate // 2 or samples > rate * 60 * 30:
        return None
    audio = np.concatenate(pieces).astype(np.float32)
    audio *= 1.0 / 32768
    if np.max(np.abs(audio)) < 0.001:
        return None
    return audio


def lyric_lines(segments, duration):
    result = []
    for segment in segments:
        if (not segment.words or segment.no_speech_prob > 0.55 or
                segment.avg_logprob < -0.9 or segment.compression_ratio > 2.3):
            continue
        line = []

        def finish():
            if not line:
                return
            # Discard weak isolated guesses rather than filling gaps with likely words.
            probabilities = [word.probability for word in line]
            threshold = 0.82 if len(line) == 1 else 0.68
            if sum(probabilities) / len(line) >= threshold:
                words = [{"Start": word.start, "End": min(word.end, duration),
                          "Text": word.word.strip()} for word in line]
                result.append({"Start": words[0]["Start"], "End": words[-1]["End"],
                               "Text": "".join(word.word for word in line).strip(), "Words": words})
            line.clear()

        for word in segment.words:
            if (not word.word.strip() or not math.isfinite(word.probability) or word.probability < 0.50 or
                    not math.isfinite(word.start) or not math.isfinite(word.end) or
                    word.start < 0 or word.start >= min(word.end, duration)):
                finish()
                continue
            if line and (word.start - line[-1].end > 0.9 or word.end - line[0].start > 7 or len(line) >= 12):
                finish()
            line.append(word)
        finish()
    return result


def transcribe():
    folder = cached_model(Path(os.environ["SPEAKTAB_LYRIC_CACHE"]))
    if folder is None:
        return []
    # Match the companion venv's configured dependency folders without loading
    # working-directory modules, PYTHONPATH, .pth hooks, or user startup scripts.
    sys.path.append(os.environ["SPEAKTAB_LYRIC_PACKAGES"])
    if os.environ["SPEAKTAB_LYRIC_INCLUDE_SYSTEM"] == "1":
        sys.path.extend([site.getusersitepackages(), str(Path(sys.base_prefix) / "Lib" / "site-packages")])
    from faster_whisper import WhisperModel
    from faster_whisper.vad import VadOptions, get_speech_timestamps

    audio = load_local_audio(Path(os.environ["SPEAKTAB_LYRIC_FILE"]))
    if audio is None:
        return []
    options = VadOptions(threshold=0.55, min_speech_duration_ms=220, min_silence_duration_ms=550,
                         speech_pad_ms=180)
    voiced = get_speech_timestamps(audio, options)
    if not voiced:
        return []
    # An explicit local model directory and tokenizer keep model loading offline.
    model = WhisperModel(str(folder), device="cpu", compute_type="int8", cpu_threads=min(os.cpu_count() or 1, 4),
                         local_files_only=True)
    segments, _ = model.transcribe(audio, task="transcribe", beam_size=3, temperature=0.0,
                                   condition_on_previous_text=False, word_timestamps=True,
                                   vad_filter=True, vad_parameters=options, no_speech_threshold=0.55,
                                   log_prob_threshold=-0.9, hallucination_silence_threshold=1.2)
    return lyric_lines(segments, len(audio) / 16000.0)


if __name__ == "__main__":
    print(json.dumps(transcribe(), ensure_ascii=True, allow_nan=False, separators=(",", ":")))

