package org.speaktab.practice;

import android.content.Context;
import android.view.KeyEvent;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputConnection;
import android.view.inputmethod.InputConnectionWrapper;
import android.view.inputmethod.TextAttribute;
import android.widget.EditText;
import java.util.function.Consumer;

/** A temporary, explicit test field; it never records input elsewhere in the app. */
final class KeyboardProbe extends EditText {
 private final Consumer<String> report;
 KeyboardProbe(Context context,Consumer<String> report){super(context);this.report=report;setSingleLine(true);setTextSize(20);setHint("Keyboard test box");}
 private void record(KeyEvent event){
  if(event.getAction()!=KeyEvent.ACTION_DOWN)return;
  report.accept("Key: "+KeyEvent.keyCodeToString(event.getKeyCode())+". Control "+(event.isCtrlPressed()?"on":"off")+", Alt "+(event.isAltPressed()?"on":"off")+", Shift "+(event.isShiftPressed()?"on":"off")+".");
 }
 @Override public boolean dispatchKeyEvent(KeyEvent event){record(event);return super.dispatchKeyEvent(event);}
 @Override public boolean dispatchKeyShortcutEvent(KeyEvent event){record(event);return super.dispatchKeyShortcutEvent(event);}
 @Override public InputConnection onCreateInputConnection(EditorInfo outAttrs){
  InputConnection base=super.onCreateInputConnection(outAttrs);
  if(base==null)return null;
  return new InputConnectionWrapper(base,false){
   @Override public boolean sendKeyEvent(KeyEvent event){record(event);return super.sendKeyEvent(event);}
   @Override public boolean commitText(CharSequence text,int cursor){report.accept("Braille input supplied text without Control or Alt key information. Text contents were not recorded in this result.");return super.commitText(text,cursor);}
   @Override public boolean commitText(CharSequence text,int cursor,TextAttribute attributes){report.accept("Braille input supplied text without Control or Alt key information. Text contents were not recorded in this result.");return super.commitText(text,cursor,attributes);}
  };
 }
}
