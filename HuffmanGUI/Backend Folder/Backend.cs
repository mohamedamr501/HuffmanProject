
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace HuffmanGUI.Backend
{
    internal class Backend
    {
        private string exePath = Path.GetFullPath(
     Path.Combine(AppContext.BaseDirectory,
     @"..\..\..\..\x64\Debug\Application.exe"));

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

            if (string.IsNullOrWhiteSpace(filePath))
            {
                result.Success = false;
                result.Error = "File path cannot be empty.";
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

        public ProcessResult CompressFile(string filePath, string outputPath = "")

        {
            if (!File.Exists(filePath))
            {
                return CreateError("Input file not found.");
            }

            string? outputDirectory = string.IsNullOrWhiteSpace(outputPath)
      ? Path.GetDirectoryName(filePath)
      : outputPath;
            if (string.IsNullOrWhiteSpace(outputDirectory) ||
                !Directory.Exists(outputDirectory))
            {
                return CreateError("Output directory not found.");
            }

            string compressedFile = filePath + ".com";
            string codesFile = filePath + ".cod";

            if (File.Exists(compressedFile) || File.Exists(codesFile))
            {
                return CreateError(
                    "Compression output already exists. Rename or move the existing output files first."
                );
            }
            string finalCompressed = Path.Combine(outputDirectory,
    Path.GetFileName(compressedFile));

            string finalCodes = Path.Combine(outputDirectory,
                Path.GetFileName(codesFile));
            ProcessResult result = RunApplication("-c", filePath);
            if (!result.Success)
            {
                return result;
            }
            if (compressedFile != finalCompressed)
            {
                if (File.Exists(finalCompressed) || File.Exists(finalCodes))
                {
                    return CreateError("Output files already exist.");
                }
                try
                {
                    File.Move(compressedFile, finalCompressed);
                    File.Move(codesFile, finalCodes);
                }
                catch (Exception ex)
                {
                    return CreateError(ex.Message);
                }
            }
            return result;
        }


        public ProcessResult DecompressFile(string filePath, string outputPath = "")
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return CreateError("Please select a compressed file.");
            }

            if (!File.Exists(filePath))
            {
                return CreateError("Input file not found.");
            }

            if (!Path.GetExtension(filePath).Equals(".com", StringComparison.OrdinalIgnoreCase))
            {
                return CreateError("Please select a .com file.");
            }

            string codesFile = Path.ChangeExtension(filePath, ".cod");

            if (!File.Exists(codesFile))
            {
                return CreateError("Matching .cod file not found.");
            }

            string outputFile = Path.Combine(
                Path.GetDirectoryName(filePath)!,
                Path.GetFileNameWithoutExtension(filePath)
            );
            string finalOutputFile = string.IsNullOrWhiteSpace(outputPath)
    ? outputFile
    : Path.Combine(outputPath, Path.GetFileName(outputFile));
            if (File.Exists(outputFile) || File.Exists(finalOutputFile))
            {
                return CreateError("Output file already exists. Rename or move it first.");
            }

            ProcessResult result = RunApplication("-d", filePath);

            if (!result.Success)
            {
                return result;
            }

            try
            {
                if (!string.Equals(Path.GetFullPath(outputFile),
                    Path.GetFullPath(finalOutputFile),
                    StringComparison.OrdinalIgnoreCase))
                {
                    File.Move(outputFile, finalOutputFile);
                }
            }
            catch (Exception ex)
            {
                return CreateError(ex.Message);
            }

            return result;
        }


        public List<ProcessResult> CompressFolder(string folderPath, string outputPath = "")
        {
            List<ProcessResult> results = new List<ProcessResult>();

            if (string.IsNullOrWhiteSpace(folderPath) ||
                !Directory.Exists(folderPath))
            {
                results.Add(CreateError("Folder not found."));
                return results;
            }

            try
            {
                string[] files = Directory.GetFiles(folderPath);

                foreach (string file in files)
                {
                    string extension = Path.GetExtension(file);

                    if (extension.Equals(".com", StringComparison.OrdinalIgnoreCase) ||
                        extension.Equals(".cod", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    results.Add(CompressFile(file, outputPath));
                }

                if (results.Count == 0)
                {
                    results.Add(CreateError("No files found to compress."));
                }
            }
            catch (Exception ex)
            {
                results.Add(CreateError(ex.Message));
            }

            return results;
        }
        public List<ProcessResult> DecompressFolder(string folderPath, string outputPath = "")
        {
            List<ProcessResult> results = new List<ProcessResult>();

            if (string.IsNullOrWhiteSpace(folderPath) ||
                !Directory.Exists(folderPath))
            {
                results.Add(CreateError("Folder not found."));
                return results;
            }

            try
            {
                string[] files = Directory.GetFiles(folderPath, "*.com");

                foreach (string file in files)
                {


                    results.Add(DecompressFile(file, outputPath));
                }

                if (results.Count == 0)
                {
                    results.Add(CreateError("No files found to decompress."));
                }
            }
            catch (Exception ex)
            {
                results.Add(CreateError(ex.Message));
            }

            return results;
        }
        private ProcessResult CreateError(string message)
        {
            return new ProcessResult
            {
                Success = false,
                ExitCode = -1,
                Error = message
            };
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
