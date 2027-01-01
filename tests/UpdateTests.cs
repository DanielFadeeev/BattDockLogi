using System;
using System.IO;
using System.Reflection;
using BattDockLogi;

class UpdateTests
{
    static void Reject(Action action)
    {
        try { action(); }
        catch (InvalidDataException) { return; }
        throw new Exception("Unexpected acceptance");
    }

    static string Metadata(string tag, string hash, int size)
    {
        return "{\"tag_name\":\"" + tag + "\",\"assets\":[{\"name\":\"BattDockLogi.exe\"," +
            "\"browser_download_url\":\"" + ManualUpdate.Releases + "/download/" + tag +
            "/BattDockLogi.exe\",\"size\":" + size + ",\"digest\":\"sha256:" + hash + "\"}]}";
    }

    static void Main(string[] args)
    {
        BatteryTests.Run();
        string hash = new string('a', 64);
        string json = Metadata("v1.2.3", hash, 10);
        Reject(() => ManualUpdate.Parse(json.Replace("DanielFadeeev", "other")));
        Reject(() => ManualUpdate.Parse(json.Replace("https:", "http:")));
        Reject(() => ManualUpdate.Parse(json.Replace(hash, "0")));
        Reject(() => ManualUpdate.Parse(json.Replace("v1.2.3", "v1.2.3-rc")));
        Reject(() => ManualUpdate.Parse(json.Replace("{\"tag", "{\"prerelease\":true,\"tag")));
        Reject(() => ManualUpdate.Parse(json.Replace("{\"tag", "{\"draft\":true,\"tag")));
        Reject(() => ManualUpdate.Parse(json).Install(new byte[10], "unused.exe"));
        Reject(() => ManualUpdate.Parse(Metadata("v0.0.0", hash, 10)).Install(new byte[10], "unused.exe"));
        Console.WriteLine("Metadata and payload rejection passed");
        if (args.Length == 0) return;

        // Optional integration test. Only use a disposable test executable.
        var release = ManualUpdate.Check();
        byte[] data = release.Download();
        string exe = Assembly.GetExecutingAssembly().Location;
        if (Path.GetFileName(exe) != "UpdateTests.exe") throw new Exception("Unexpected test path");
        string backup = release.Install(data, exe);
        if (!File.Exists(backup) || AssemblyName.GetAssemblyName(exe).Version != release.Version)
            throw new Exception("Installation failed");
        File.Move(exe, exe + ".download");
        File.Move(backup, exe);
        Console.WriteLine("Installed and restored test copy: " + release.Version);
    }
}
