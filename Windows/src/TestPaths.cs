using System;using System.IO;
static class TestPaths {
 public static string Fixtures{get{return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","fixtures"));}}
 public static string Fixture(string name){return Path.Combine(Fixtures,name);}
}
