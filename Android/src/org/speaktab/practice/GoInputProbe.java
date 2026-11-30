package org.speaktab.practice;

import android.content.Context;
import android.os.Looper;
import android.view.KeyEvent;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputConnection;
import android.view.inputmethod.InputConnectionWrapper;
import android.view.inputmethod.TextAttribute;
import android.widget.EditText;
import java.util.function.Consumer;

/** Ephemeral input-path observations for the Go fields only. */
final class GoInputProbe extends EditText {
 private final String field;
 private final Consumer<String> report;

 GoInputProbe(Context context,String field,Consumer<String> report){
  super(context);
  this.field=field;
  this.report=report;
 }

 private void record(String event){
  String line=field+": "+event;
  if(Looper.myLooper()==Looper.getMainLooper())report.accept(line);
  else post(()->report.accept(line));
 }

 private void recordKey(String source,KeyEvent event){
  if(event==null)return;
  String action=event.getAction()==KeyEvent.ACTION_DOWN?"down":event.getAction()==KeyEvent.ACTION_UP?"up":"other";
  record(source+" "+KeyEvent.keyCodeToString(event.getKeyCode())+" "+action+" repeat "+event.getRepeatCount());
 }

 private static String categories(CharSequence text){
  if(text==null)return "null";
  int count=0,digits=0,spaces=0,braille=0,punctuation=0,other=0;
  for(int at=0;at<text.length();){
   int cp=Character.codePointAt(text,at);at+=Character.charCount(cp);count++;
   if(Character.getType(cp)==Character.DECIMAL_DIGIT_NUMBER)digits++;
   else if(Character.isWhitespace(cp)||Character.isSpaceChar(cp)||cp==0x2800||cp==0x200b)spaces++;
   else if(cp>=0x2801&&cp<=0x28ff)braille++;
   else if(".,:;+-/".indexOf(cp)>=0)punctuation++;
   else other++;
  }
  return "characters "+count+", digits "+digits+", spaces "+spaces+", Braille cells "+braille+", punctuation "+punctuation+", other "+other;
 }

 @Override public boolean dispatchKeyEvent(KeyEvent event){
  recordKey("view key",event);
  return super.dispatchKeyEvent(event);
 }

 @Override public InputConnection onCreateInputConnection(EditorInfo outAttrs){
  InputConnection base=super.onCreateInputConnection(outAttrs);
  record("input connection "+(base==null?"unavailable":"created"));
  if(base==null)return null;
  return new InputConnectionWrapper(base,false){
   @Override public boolean sendKeyEvent(KeyEvent event){
    recordKey("input key",event);
    return super.sendKeyEvent(event);
   }
   @Override public boolean performEditorAction(int actionCode){
    record("editor action "+actionCode);
    return super.performEditorAction(actionCode);
   }
   @Override public boolean commitText(CharSequence text,int newCursorPosition){
    record("commit text: "+categories(text));
    return super.commitText(text,newCursorPosition);
   }
   @Override public boolean commitText(CharSequence text,int newCursorPosition,TextAttribute attributes){
    record("commit text with attributes: "+categories(text));
    return super.commitText(text,newCursorPosition,attributes);
   }
   @Override public boolean setComposingText(CharSequence text,int newCursorPosition){
    record("compose text: "+categories(text));
    return super.setComposingText(text,newCursorPosition);
   }
   @Override public boolean setComposingText(CharSequence text,int newCursorPosition,TextAttribute attributes){
    record("compose text with attributes: "+categories(text));
    return super.setComposingText(text,newCursorPosition,attributes);
   }
   @Override public boolean finishComposingText(){
    record("finish composing");
    return super.finishComposingText();
   }
  };
 }
}
