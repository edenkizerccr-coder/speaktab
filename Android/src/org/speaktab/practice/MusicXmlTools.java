package org.speaktab.practice;
import java.io.*;import java.nio.charset.StandardCharsets;import java.util.*;import java.util.zip.*;import javax.xml.transform.*;import javax.xml.transform.dom.DOMSource;import javax.xml.transform.stream.StreamResult;import org.w3c.dom.*;
/** Bounded source-preserving XML operations; no external entities or network. */
public final class MusicXmlTools {
 public static ArrayList<Element> children(Node parent,String name){ArrayList<Element> out=new ArrayList<>();if(parent!=null)for(Node n=parent.getFirstChild();n!=null;n=n.getNextSibling())if(n instanceof Element&&(name.isEmpty()||n.getNodeName().equals(name)))out.add((Element)n);return out;}
 public static String text(Element parent,String name){return ReadingImporter.value(parent,name);}
 public static double number(Element parent,String name,double fallback){try{return Double.parseDouble(text(parent,name));}catch(Exception e){return fallback;}}
 public static Document parse(String xml)throws Exception{if(xml.length()>16*1024*1024)throw new IOException("The structured score exceeds the local XML limit.");return ReadingImporter.xml(xml.getBytes(StandardCharsets.UTF_8));}
 public static Document source(byte[] bytes,String name)throws Exception{
  if(name.toLowerCase(Locale.ROOT).endsWith(".mxl")){
   HashMap<String,byte[]> entries=new HashMap<>();long total=0;try(ZipInputStream z=new ZipInputStream(new ByteArrayInputStream(bytes))){for(ZipEntry e;(e=z.getNextEntry())!=null;){if(e.isDirectory())continue;byte[] b=ReadingImporter.readBounded(z,32*1024*1024);total+=b.length;if(total>32*1024*1024)throw new IOException("Expanded MusicXML exceeds32 MB.");entries.put(e.getName(),b);}}
   byte[] container=entries.get("META-INF/container.xml");if(container==null)throw new IOException("Missing MusicXML container.");NodeList roots=ReadingImporter.xml(container).getElementsByTagName("rootfile");if(roots.getLength()==0)throw new IOException("Missing MusicXML score root.");bytes=entries.get(((Element)roots.item(0)).getAttribute("full-path"));if(bytes==null)throw new IOException("MusicXML root was not found.");
  }
  String xml=ReadingImporter.decode(bytes);if(xml.matches("(?is).*<!\\s*ENTITY.*")||xml.matches("(?s).*<!DOCTYPE[^>]*\\[.*"))throw new IOException("MusicXML entity definitions are unsupported.");xml=xml.replaceFirst("(?s)<!DOCTYPE[^>]*>","");Document d=parse(xml);
  if(d.getDocumentElement().getNodeName().equals("score-timewise"))d=partwise(d);
  if(!d.getDocumentElement().getNodeName().equals("score-partwise"))throw new IOException("A score-partwise or score-timewise MusicXML file is required.");return d;
 }
 private static Document partwise(Document original)throws Exception{
  Document d=parse("<score-partwise version='4.0'/>");Element out=d.getDocumentElement(),root=original.getDocumentElement();for(Element e:children(root,""))if(!e.getTagName().equals("measure"))out.appendChild(d.importNode(e,true));
  Element list=ReadingImporter.child(root,"part-list");if(list==null)throw new IOException("Missing part list.");for(Element entry:children(list,"score-part")){Element part=d.createElement("part");part.setAttribute("id",entry.getAttribute("id"));out.appendChild(part);for(Element old:children(root,"measure")){Element measure=d.createElement("measure");for(int a=0;a<old.getAttributes().getLength();a++){Node n=old.getAttributes().item(a);measure.setAttribute(n.getNodeName(),n.getNodeValue());}for(Element source:children(old,"part"))if(source.getAttribute("id").equals(entry.getAttribute("id")))for(Node n=source.getFirstChild();n!=null;n=n.getNextSibling())measure.appendChild(d.importNode(n,true));part.appendChild(measure);}}
  return d;
 }
 public static String serialize(Node node)throws Exception{TransformerFactory f=TransformerFactory.newInstance();try{f.setFeature(javax.xml.XMLConstants.FEATURE_SECURE_PROCESSING,true);}catch(Exception ignored){}Transformer t=f.newTransformer();t.setOutputProperty(OutputKeys.ENCODING,"UTF-8");t.setOutputProperty(OutputKeys.OMIT_XML_DECLARATION,"yes");StringWriter w=new StringWriter();t.transform(new DOMSource(node),new StreamResult(w));return w.toString();}
 public static Element miscellaneous(Document d){Element root=d.getDocumentElement(),id=ReadingImporter.child(root,"identification");if(id==null){id=d.createElement("identification");root.insertBefore(id,ReadingImporter.child(root,"part-list"));}Element misc=ReadingImporter.child(id,"miscellaneous");if(misc==null){misc=d.createElement("miscellaneous");id.appendChild(misc);}return misc;}
 public static void field(Document d,String name,String text){Element f=d.createElement("miscellaneous-field");f.setAttribute("name",name);f.setTextContent(text);miscellaneous(d).appendChild(f);}
 public static byte[] utf8(String value){return value.getBytes(StandardCharsets.UTF_8);}
 public static void write(File target,byte[] bytes)throws IOException{File parent=target.getParentFile();if(parent!=null&&!parent.exists()&&!parent.mkdirs())throw new IOException("Could not create the repair folder.");File temp=new File(target.getPath()+".writing"),backup=new File(target.getPath()+".previous");try(FileOutputStream out=new FileOutputStream(temp)){out.write(bytes);out.getFD().sync();}if(target.exists()){if(backup.exists()&&!backup.delete())throw new IOException("Could not retain the previous saved result.");if(!target.renameTo(backup))throw new IOException("Could not preserve the previous saved result.");}if(!temp.renameTo(target)){if(!target.exists()&&backup.exists())backup.renameTo(target);throw new IOException("Could not save the new result; previous copy is retained.");}}
 public static byte[] read(File path,int max)throws IOException{try(InputStream in=new FileInputStream(path)){return ReadingImporter.readBounded(in,max);}}
 public static byte[] decoderInput(Document original)throws Exception{
  // Android can import score elements but cannot clone the document node.
  Document copy = original.getImplementation().createDocument(null, null, null);
  copy.appendChild(copy.importNode(original.getDocumentElement(), true));
  NodeList all = copy.getElementsByTagName("staff-details");
  for(int n=0;n<all.getLength();n++){Element staff=(Element)all.item(n);ArrayList<Element> tuning=MusicXmlTools.children(staff,"staff-tuning");if(tuning.isEmpty())continue;TreeSet<Integer> lines=new TreeSet<>();
   for(Element item:tuning){int line;try{line=Integer.parseInt(item.getAttribute("line"));}catch(Exception e){throw new IOException("Incomplete supplied string tuning; MusicXML retained.");}if(line<1||ReadingImporter.child(item,"tuning-step")==null||ReadingImporter.child(item,"tuning-octave")==null||!lines.add(line))throw new IOException("Incomplete or duplicate supplied string tuning; MusicXML retained.");}
   if(lines.first()!=1||lines.last()!=tuning.size())throw new IOException("Nonconsecutive supplied string tuning; MusicXML retained.");Element count=ReadingImporter.child(staff,"staff-lines");if(count==null){count=copy.createElement("staff-lines");staff.insertBefore(count,staff.getFirstChild());}count.setTextContent(Integer.toString(tuning.size()));
  }
  for(Element part:MusicXmlTools.children(copy.getDocumentElement(),"part")){
   LinkedHashMap<String,Element> known=new LinkedHashMap<>();ArrayList<Element> measures=MusicXmlTools.children(part,"measure");
   for(Element measure:measures){Element attributes=ReadingImporter.child(measure,"attributes");if(attributes!=null)for(Element staff:MusicXmlTools.children(attributes,"staff-details"))if(!MusicXmlTools.children(staff,"staff-tuning").isEmpty())known.put(staff.hasAttribute("number")?staff.getAttribute("number"):"1",staff);
    LinkedHashSet<String> needed=new LinkedHashSet<>();for(Element note:MusicXmlTools.children(measure,"note")){Element notation=ReadingImporter.child(note,"notations"),tech=notation==null?null:ReadingImporter.child(notation,"technical");if(tech!=null&&ReadingImporter.child(tech,"string")!=null)needed.add(ReadingImporter.value(note,"staff").isEmpty()?"1":ReadingImporter.value(note,"staff"));}
    for(String lane:needed){if(known.containsKey(lane))continue;ArrayList<Element> donors=new ArrayList<>();for(Map.Entry<String,Element> donor:known.entrySet()){boolean tab=false,played=false;for(Element m:measures){Element a=ReadingImporter.child(m,"attributes");if(a!=null)for(Element clef:MusicXmlTools.children(a,"clef"))if(clef.getAttribute("number").equals(donor.getKey())&&ReadingImporter.value(clef,"sign").equals("TAB"))tab=true;for(Element note:MusicXmlTools.children(m,"note"))if(ReadingImporter.value(note,"staff").equals(donor.getKey())&&ReadingImporter.child(note,"pitch")!=null)played=true;}if(tab&&!played)donors.add(donor.getValue());}
     if(donors.size()!=1)continue;if(attributes==null){attributes=copy.createElement("attributes");measure.insertBefore(attributes,measure.getFirstChild());}Element added=(Element)donors.get(0).cloneNode(true);added.setAttribute("number",lane);attributes.appendChild(added);known.put(lane,added);
    }
   }
  }
  return MusicXmlTools.utf8(MusicXmlTools.serialize(copy));
 }
}
