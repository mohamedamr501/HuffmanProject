using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.IO;

namespace HuffmanGUI.Backend
{
    internal class Backend
    {
        private string exePath =
    @"D:\youssef\Data structure\GUI huffman project\x64\Debug\Application.exe";

        public bool RunApplication(string command, string filePath)
        {
            if (!File.Exists(exePath))
            {
                return false;
            }

            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.FileName = exePath;
            startInfo.ArgumentList.Add(command);
            startInfo.ArgumentList.Add(filePath);

            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                return process.ExitCode == 0;
            }
        }
    }
}