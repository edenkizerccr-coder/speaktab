using System;using System.Text;using System.Runtime.InteropServices;
class PrivateDesktopLauncher {
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct Startup {public int cb;public string reserved,desktop,title;public int x,y,width,height,xchars,ychars,fill,flags;public short show,reservedCount;public IntPtr reservedPointer,input,output,error;}
 [StructLayout(LayoutKind.Sequential)]struct ProcessInfo {public IntPtr process,thread;public uint processId,threadId;}
 [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr CreateDesktop(string name,IntPtr device,IntPtr mode,uint flags,uint access,IntPtr security);
 [DllImport("user32.dll")]static extern bool CloseDesktop(IntPtr desktop);
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern bool CreateProcess(string app,StringBuilder command,IntPtr processSecurity,IntPtr threadSecurity,bool inherit,uint flags,IntPtr environment,string directory,ref Startup startup,out ProcessInfo process);
 [DllImport("kernel32.dll")]static extern IntPtr GetStdHandle(int kind);
 [DllImport("kernel32.dll")]static extern bool SetHandleInformation(IntPtr handle,uint mask,uint flags);
 [DllImport("kernel32.dll")]static extern uint WaitForSingleObject(IntPtr handle,uint timeout);
 [DllImport("kernel32.dll")]static extern bool GetExitCodeProcess(IntPtr process,out uint exit);
 [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr handle);
 static string Quote(string value){return "\""+value.Replace("\"","\\\"")+"\"";}
 static int Main(string[] args){IntPtr desktop=IntPtr.Zero;try{
  if(args.Length!=2)throw new Exception("Expected isolated runner and check executable.");
  string name="SpeakTabChecks-"+Guid.NewGuid().ToString("N");desktop=CreateDesktop(name,IntPtr.Zero,IntPtr.Zero,0,0x01FF,IntPtr.Zero);if(desktop==IntPtr.Zero)throw new Exception("CreateDesktop failed: "+Marshal.GetLastWin32Error());
  var startup=new Startup{cb=Marshal.SizeOf(typeof(Startup)),desktop="winsta0\\"+name,flags=0x101,show=1,input=GetStdHandle(-10),output=GetStdHandle(-11),error=GetStdHandle(-12)};
  foreach(IntPtr handle in new[]{startup.input,startup.output,startup.error})if(handle!=IntPtr.Zero&&handle!=new IntPtr(-1))SetHandleInformation(handle,1,1);
  ProcessInfo child;if(!CreateProcess(args[0],new StringBuilder(Quote(args[0])+" "+Quote(args[1])),IntPtr.Zero,IntPtr.Zero,true,0x08000000,IntPtr.Zero,Environment.CurrentDirectory,ref startup,out child))throw new Exception("CreateProcess failed: "+Marshal.GetLastWin32Error());
  try{WaitForSingleObject(child.process,0xffffffff);uint code;if(!GetExitCodeProcess(child.process,out code))throw new Exception("Could not read check exit status.");return (int)code;}finally{CloseHandle(child.thread);CloseHandle(child.process);}
 }catch(Exception e){Console.Error.WriteLine(e);return 1;}finally{if(desktop!=IntPtr.Zero)CloseDesktop(desktop);}}
}



