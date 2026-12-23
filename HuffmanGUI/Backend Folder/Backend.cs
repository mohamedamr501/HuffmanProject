
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace HuffmanGUI.Backend
{
    internal class Backend
    {
        private string exePath =
            @"D:\youssef\Data structure\GUI huffman project\x64\Debug\Application.exe";

        public ProcessResult RunApplication(string command, string filePath)
        {
            ProcessResult result = new ProcessResult();

            if (!File.Exists(exePath))
            {
                result.Success = false;
                result.Error = "Application.exe not found.";
                result.ExitCode = -1;
                return result;
            }

            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.FileName = exePath;
            startInfo.ArgumentList.Add(command);
            startInfo.ArgumentList.Add(filePath);

            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;

            try
            {
                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();

                    result.Output = process.StandardOutput.ReadToEnd();
                    result.Error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    result.ExitCode = process.ExitCode;
                    result.Success = process.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ExitCode = -1;
                result.Error = ex.Message;
            }

            return result;
        }

        public ProcessResult CompressFile(string filePath)
        {
            return RunApplication("-c", filePath);
        }

        public ProcessResult DecompressFile(string filePath)
        {
            return RunApplication("-d", filePath);
        }

        public List<ProcessResult> CompressFolder(string folderPath)
        {
            List<ProcessResult> results = new List<ProcessResult>();

            if (!Directory.Exists(folderPath))
            {
                results.Add(new ProcessResult
                {
                    Success = false,
                    ExitCode = -1,
                    Error = "Folder not found."
                });

                return results;
            }

            string[] files = Directory.GetFiles(folderPath);

            foreach (string file in files)
            {
                string extension = Path.GetExtension(file);

                if (extension.Equals(".com", StringComparison.OrdinalIgnoreCase) ||
                    extension.Equals(".cod", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                ProcessResult result = CompressFile(file);
                results.Add(result);
            }

            return results;
        }
    }

    internal class ProcessResult
    {
        public bool Success { get; set; }
        public int ExitCode { get; set; }
        public string Output { get; set; } = "";
        public string Error { get; set; } = "";
    }
}
