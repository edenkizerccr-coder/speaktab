"""Compile and package this SpeakTab edition as an aligned, unsigned Android APK."""
import argparse
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
from urllib.request import urlopen
from xml.etree import ElementTree
from zipfile import ZIP_DEFLATED, ZipFile
ROOT = Path(__file__).resolve().parent
R8_URL = "https://dl.google.com/dl/android/maven2/com/android/tools/r8/9.5.28/r8-9.5.28.jar"
R8_DIGEST = "38a9ffaaebbd17d1514e3ecbff5a85b989bb13c551b9e224c7409514eea84ff5"
RUNTIME_JARS = ("alphaTab-1.8.4.jar", "kotlin-stdlib-2.2.20.jar", "nimbus-jose-jwt-10.10.jar", "vosk-android-0.3.75.jar", "jna-5.18.1.jar", "okhttp-jvm-5.5.1.jar", "okio-jvm-3.18.1.jar")
def tool(folder, name):
    path = folder / (name + ".exe" if os.name == "nt" else name)
    if not path.is_file():
        raise SystemExit("Missing build tool: " + str(path))
    return str(path)
def file_hash(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()
def run(*args):
    subprocess.run([str(arg) for arg in args], check=True)
def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--jdk", type=Path, default=os.getenv("JAVA_HOME"), help="JDK 21 installation directory")
    parser.add_argument("--sdk", type=Path, default=os.getenv("ANDROID_HOME") or os.getenv("ANDROID_SDK_ROOT"), help="Android SDK installation directory")
    parser.add_argument("--android-jar", type=Path, help="Optional alternative path to Android 35 android.jar")
    parser.add_argument("--build-tools", type=Path, help="Optional alternative directory for Android Build Tools 35.0.0")
    parser.add_argument("--r8", type=Path, help="Existing Google R8 9.5.28 jar for an offline build")
    args = parser.parse_args()
    if not args.jdk or not (args.sdk or (args.android_jar and args.build_tools)):
        parser.error("Set JAVA_HOME and ANDROID_HOME, or supply the corresponding tool paths.")
    jdk = Path(args.jdk) / "bin"
    sdk_jar = args.android_jar or Path(args.sdk) / "platforms" / "android-35" / "android.jar"
    bt = args.build_tools or Path(args.sdk) / "build-tools" / "35.0.0"
    if not sdk_jar.is_file():
        parser.error("Install the Android SDK Platform for API 35.")
    # Use the checked-in manifest and assets for this exact public edition.
    manifest = ROOT / "AndroidManifest.xml"
    root = ElementTree.parse(manifest).getroot()
    ns = "{http://schemas.android.com/apk/res/android}"
    sdk = root.find("uses-sdk")
    minimum = sdk.get(ns + "minSdkVersion")
    target = sdk.get(ns + "targetSdkVersion")
    version = root.get(ns + "versionName")
    out = ROOT / "out"
    out.mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(prefix="speaktab-build-", dir=out) as scratch:
        stage = Path(scratch)
        classes = stage / "classes"
        dex = stage / "dex"
        classes.mkdir()
        dex.mkdir()
        compiler = args.r8 or out / "r8-9.5.28.jar"
        if not args.r8 and not compiler.exists():
            downloaded = stage / "r8.jar"
            with urlopen(R8_URL, timeout=120) as stream, downloaded.open("wb") as target_stream:
                shutil.copyfileobj(stream, target_stream)
            if file_hash(downloaded) != R8_DIGEST:
                raise SystemExit("Downloaded R8 jar does not match the release checksum.")
            downloaded.replace(compiler)
        if not compiler.is_file() or file_hash(compiler) != R8_DIGEST:
            raise SystemExit("Supply Google's unmodified R8 9.5.28 compiler jar.")
        libs = ROOT / "libs"
        sources = sorted((ROOT / "src").rglob("*.java"))
        run(tool(jdk, "javac"), "--release", "11", "-encoding", "UTF-8", "-cp",
            str(libs / "*") + os.pathsep + str(sdk_jar), "-d", classes, *sources)
        base = stage / "base.apk"
        run(tool(bt, "aapt2"), "link", "-I", sdk_jar, "--manifest", manifest, "-o", base,
            "--min-sdk-version", minimum, "--target-sdk-version", target)
        compiled_classes = stage / "application-classes.jar"
        with ZipFile(compiled_classes, "w") as archive:
            for p in sorted(classes.rglob("*.class")):
                archive.write(p, p.relative_to(classes).as_posix())
        run(tool(jdk, "java"), "-cp", compiler, "com.android.tools.r8.D8", "--release",
            "--min-api", minimum, "--lib", sdk_jar, "--output", dex,
            compiled_classes, *(libs / n for n in RUNTIME_JARS))
        with ZipFile(base, "a", ZIP_DEFLATED) as apk:
            for p in sorted(dex.glob("*.dex")):
                apk.write(p, p.name)
            for folder, prefix in (("licenses", "assets/licenses/"), ("assets", "assets/"), ("native-libs", "lib/")):
                tree = ROOT / folder
                for p in sorted(tree.rglob("*")):
                    if p.is_file():
                        apk.write(p, prefix + p.relative_to(tree).as_posix())
        aligned = stage / "aligned.apk"
        run(tool(bt, "zipalign"), "-P", "16", "-f", "4", base, aligned)
        run(tool(bt, "zipalign"), "-c", "-P", "16", "4", aligned)
        output = out / ("SpeakTab-" + version + "-unsigned.apk")
        aligned.replace(output)
    print("Unsigned APK:", output)
if __name__ == "__main__":
    main()

