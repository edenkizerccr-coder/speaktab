package org.speaktab.practice;
import java.util.Arrays;
/** Repeatable question entry on safe screens; note and key editors stay protected. */
public final class QuestionNavigation {
 private QuestionNavigation(){}
 public static boolean shortcutAvailable(String page){return Arrays.asList("Reading","Library","Ask ChatGPT","ChatGPT answer","ChatGPT account settings","AI connection","Reading information","Full reading","Bookmarks and notes","Help and testing","All practice notes","Saved practice passages","Practice passage","Export readable reading","Device hotkeys","Waiting for ChatGPT","Waiting for ChatGPT plan answer").contains(page);}
 public static boolean readingReturnAvailable(String page){return (page.equals("Find musical markings")||page.startsWith("Repair — ")||shortcutAvailable(page)||page.equals("Full explanation of this beat")||page.equals("Supplied lyrics at this beat"))&&!page.equals("Library");}
 public static boolean chatGPTScreen(String page){return Arrays.asList("Ask ChatGPT","ChatGPT answer","ChatGPT account settings","AI connection","API key connection settings","ChatGPT sign-in","Waiting for ChatGPT","Waiting for ChatGPT plan answer").contains(page);}
}
