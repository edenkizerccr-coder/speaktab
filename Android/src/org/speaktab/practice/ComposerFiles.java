package org.speaktab.practice;

import android.content.Context;
import android.util.AtomicFile;
import java.io.*;
import java.nio.charset.StandardCharsets;
import java.util.*;

/** Private composer folder. Never opens or rewrites the reader's files. */
final class ComposerFiles {
 private final File folder;
 ComposerFiles(Context context){folder=new File(context.getFilesDir(),"compositions");}
 private File file(String id)throws IOException{if(!id.matches("project[A-Za-z0-9]{1,80}"))throw new IOException("Invalid composer project identity.");if(!folder.isDirectory()&&!folder.mkdirs())throw new IOException("The private composition folder could not be created.");return new File(folder,id+".json");}
 void save(ComposerSession session)throws Exception{save(session.projectId,session.json().toString());}
 void save(String id,String workspace)throws Exception{
  if(workspace.length()>ComposerScore.MAX_CHARS)throw new IOException("The composer project is too large to save.");byte[] bytes=workspace.getBytes(StandardCharsets.UTF_8);if(bytes.length>32*1024*1024)throw new IOException("The composer project is too large to save.");
  AtomicFile atomic=new AtomicFile(file(id));FileOutputStream out=null;try{out=atomic.startWrite();out.write(bytes);atomic.finishWrite(out);}catch(IOException e){if(out!=null)atomic.failWrite(out);throw e;}
 }
 void delete(String id)throws IOException{
  File target=file(id);
  new AtomicFile(target).delete();
  if(target.exists()||new File(target.getPath()+".bak").exists()||new File(target.getPath()+".new").exists())
   throw new IOException("The composition could not be deleted.");
 }
 ComposerSession load(String id)throws Exception{byte[] bytes;try(InputStream in=new AtomicFile(file(id)).openRead()){bytes=ReadingImporter.readBounded(in,32*1024*1024);}ComposerSession s=ComposerSession.read(new String(bytes,StandardCharsets.UTF_8));if(!s.projectId.equals(id))throw new IOException("This project's identity does not match its private file. It has been kept for recovery.");return s;}
 ArrayList<String> identities(){ArrayList<String> result=new ArrayList<>();File[] files=folder.listFiles((dir,name)->name.matches("project[A-Za-z0-9]{1,80}\\.json"));if(files!=null)for(File f:files)result.add(f.getName().substring(0,f.getName().length()-5));Collections.sort(result);return result;}
}
