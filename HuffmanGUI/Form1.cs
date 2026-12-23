using System.Diagnostics;
using System.IO;
using HuffmanGUI.Backend;
using System.Collections.Generic;

namespace HuffmanGUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private HuffmanGUI.Backend.Backend backend =
          new HuffmanGUI.Backend.Backend();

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

            string inputFile = txtFilePath.Text;

            ProcessResult result = backend.CompressFile(inputFile);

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


        private void btnCompressFolder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a folder first.");
                return;
            }

            string folderPath = txtFilePath.Text;

            List<ProcessResult> results = backend.CompressFolder(folderPath);

            int successful = 0;
            int failed = 0;

            foreach (ProcessResult result in results)
            {
                if (result.Success)
                {
                    successful++;
                }
                else
                {
                    failed++;
                }
            }

            if (results.Count == 0)
            {
                MessageBox.Show("No files found to compress.");
                return;
            }

            MessageBox.Show(
                "Folder compression completed.\n\n" +
                "Successful: " + successful + "\n" +
                "Failed: " + failed,
                "Compression Results"
            );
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

    }
}
