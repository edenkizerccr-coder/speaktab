package org.speaktab.practice;

import java.util.List;

/** Stable Android launcher shortcut identities for the BrailleSense Shortcuts Manager. */
public final class DeviceCommands {
 private DeviceCommands(){}
 public static final String PREFIX="org.speaktab.practice.command.";
 public static final class Definition {
  public final String id,label,command;
  private Definition(String id,String label,String command){this.id=id;this.label=label;this.command=command;}
  public String action(){return PREFIX+id;}
 }
 public static final List<Definition> ALL=List.of(
  new Definition("open_file","Open file","open")
 );
 public static String resolve(String action){for(Definition d:ALL)if(d.action().equals(action))return d.command;return "";}
 public static boolean canActivate(String page,boolean busy){return !busy&&("Reading".equals(page)||"Library".equals(page));}
}
