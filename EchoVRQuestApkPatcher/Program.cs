using System;
using System.IO;
using System.Diagnostics;

namespace EchoVRQuestApkPatcher
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("You should already have the base Echo VR Lounge patch installed. https://github.com/marshmallow-mia/Echo-VR-Installer");
            Console.WriteLine();
            Console.WriteLine("Drag your config.json onto the window to install your own servers");
            Console.WriteLine();
            string p = null;
            if (args != null && args.Length > 0)
            {
                p = args[0].Trim('"');
            }
            else
            {
                var l = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(l)) p = l.Trim('"');
            }
            if (string.IsNullOrEmpty(p))
            {
                Console.WriteLine("No file provided.");
                return;
            }
            if (!string.Equals(Path.GetFileName(p), "config.json", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Please provide a file named config.json");
                return;
            }
            if (!File.Exists(p))
            {
                Console.WriteLine("File not found: " + p);
                return;
            }
            Console.WriteLine("Pushing to device...");
            try
            {
                var proc = new Process();
                proc.StartInfo.FileName = "adb";
                proc.StartInfo.Arguments = "push \"" + p + "\" /sdcard/readyatdawn/config.json";
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.RedirectStandardOutput = true;
                proc.StartInfo.RedirectStandardError = true;
                proc.Start();
                var outp = proc.StandardOutput.ReadToEnd();
                var err = proc.StandardError.ReadToEnd();
                proc.WaitForExit();
                if (!string.IsNullOrEmpty(outp)) Console.WriteLine(outp);
                if (!string.IsNullOrEmpty(err)) Console.WriteLine(err);
                Console.WriteLine("Done. Launch Echo VR on your Quest and enjoy! (file pushed to sdcard/readyatdawn)");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }
}