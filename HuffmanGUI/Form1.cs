
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HuffmanGUI.Backend;

namespace HuffmanGUI
{
    public partial class Form1 : Form
    {
        private HuffmanGUI.Backend.Backend backend =
            new HuffmanGUI.Backend.Backend();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Select a file";
            openFileDialog.Filter = "All Files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = openFileDialog.FileName;
            }
        }

        private void btnCompress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a file first.");
                return;
            }

            ProcessResult result = backend.CompressFile(txtFilePath.Text);

            if (result.Success)
            {
                MessageBox.Show(
                    "Compression completed successfully!\n\n" + result.Output,
                    "Success"
                );
            }
            else
            {
                MessageBox.Show(
                    "Compression failed!\n\n" +
                    "Exit Code: " + result.ExitCode + "\n" +
                    "Error: " + result.Error + "\n" +
                    "Output: " + result.Output,
                    "Error"
                );
            }
        }

        private void btnBrowseFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select a folder to compress";

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void btnCompressFolder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a folder first.");
                return;
            }

            List<ProcessResult> results =
                backend.CompressFolder(txtFilePath.Text);

            int successful = 0;
            int failed = 0;
            string details = "";

            foreach (ProcessResult result in results)
            {
                if (result.Success)
                {
                    successful++;
                }
                else
                {
                    failed++;

                    details +=
                        "Exit Code: " + result.ExitCode + "\n" +
                        "Error: " + result.Error + "\n" +
                        "Output: " + result.Output + "\n\n";
                }
            }

            if (results.Count == 0)
            {
                MessageBox.Show("No files found to compress.");
                return;
            }

            MessageBox.Show(
                "Successful: " + successful + "\n" +
                "Failed: " + failed + "\n\n" +
                details,
                "Compression Results"
            );
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private void btnDecompress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a compressed file first.");
                return;
            }

            ProcessResult result = backend.DecompressFile(txtFilePath.Text);

            if (result.Success)
            {
                MessageBox.Show(
                    "Decompression successful!\n" + result.Output,
                    "Success"
                );
            }
            else
            {
                string errorMessage = string.IsNullOrWhiteSpace(result.Error)
                    ? result.Output
                    : result.Error + "\n" + result.Output;

                MessageBox.Show(
                    errorMessage,
                    "Decompression Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
