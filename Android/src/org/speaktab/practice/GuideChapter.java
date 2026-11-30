package org.speaktab.practice;

import java.util.ArrayList;
import java.util.List;

/** One chapter of the bundled Android user guide. */
final class GuideChapter {
    final String title;
    final List<String> paragraphs = new ArrayList<>();

    private GuideChapter(String title) {
        this.title = title;
    }

    static List<GuideChapter> parse(String source) {
        List<GuideChapter> chapters = new ArrayList<>();
        GuideChapter current = null;
        for (String block : source.replace("\r\n", "\n").split("\n\\s*\n")) {
            String entry = block.trim();
            if (entry.isEmpty()) continue;
            if (entry.startsWith("# ")) {
                current = new GuideChapter(entry.substring(2).trim());
                chapters.add(current);
            } else if (current != null) {
                current.paragraphs.add(entry);
            }
        }
        if (chapters.isEmpty()) throw new IllegalArgumentException("The user guide has no chapters.");
        return chapters;
    }
}
