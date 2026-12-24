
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

private void button2_Click(object sender, EventArgs e)
{
if (rbFile.Checked)
  btnCompress_Click(sender, e);
  else
    btnCompressFolder_Click(sender, e);
}

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (rbFile.Checked)
            {
                OpenFileDialog file = new OpenFileDialog();
                if (file.ShowDialog() == DialogResult.OK)
                {
                    txtInputPath.Text = file.FileName;
                }
            }
            else
            {
                FolderBrowserDialog folder = new FolderBrowserDialog();
                if (folder.ShowDialog() == DialogResult.OK)
                {
                    txtInputPath.Text = folder.SelectedPath;
                }
            }
        }

        private void btnOutputBrowse_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folder = new FolderBrowserDialog();
            if (folder.ShowDialog() == DialogResult.OK)
            {
                txtOutputPath.Text = folder.SelectedPath;
            }   
        }
        private void btnCompress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInputPath.Text))
            {
                MessageBox.Show("Please select a file first.");
                return;
            }
            lblStatus.Text = "Processing...";
            lblStatus.Refresh();
            ProcessResult result = backend.CompressFile(txtInputPath.Text, txtOutputPath.Text);

            if (result.Success)
            {
                lblStatus.Text = "Compression successful";
                lblStatus.ForeColor = Color.Green;
                MessageBox.Show(
                    "Compression completed successfully!\n\n" + result.Output,
                    "Success"
                );
            }
            else
            {
                lblStatus.Text = "Compression failed";
                lblStatus.ForeColor = Color.Red;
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
                    txtInputPath.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void btnCompressFolder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInputPath.Text))
            {
                MessageBox.Show("Please select a folder first.");
                return;
            }
            lblStatus.Text = "Processing...";
            lblStatus.ForeColor = Color.Black;
            lblStatus.Refresh();
            List<ProcessResult> results =
               backend.CompressFolder(txtInputPath.Text, txtOutputPath.Text);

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
                lblStatus.Text = "No files found";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show("No files found to compress.");
                return;
            }
            if (failed == 0)
            {
                lblStatus.Text = "Folder compression successful";
                lblStatus.ForeColor = Color.Green;
            }
            else if (successful == 0)
            {
                lblStatus.Text = "Folder compression failed";
                lblStatus.ForeColor = Color.Red;
            }
            else
            {
                lblStatus.Text = "Folder compression completed with errors";
                lblStatus.ForeColor = Color.Orange;
            }
            MessageBox.Show(
                "Successful: " + successful + "\n" +
                "Failed: " + failed + "\n\n" +
                details,
                "Compression Results"
            );
        }
        private void btnDecompressFolder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInputPath.Text))
            {
                MessageBox.Show("Please select a folder first.");
                return;
            }
            lblStatus.Text = "Processing...";
            lblStatus.ForeColor = Color.Black;
            lblStatus.Refresh();
            List<ProcessResult> results =
               backend.DecompressFolder(txtInputPath.Text, txtOutputPath.Text);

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
                lblStatus.Text = "No files found";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show("No files found to decompress.");
                return;
            }
            if (failed == 0)
            {
                lblStatus.Text = "Folder decompression successful";
                lblStatus.ForeColor = Color.Green;
            }
            else if (successful == 0)
            {
                lblStatus.Text = "Folder compression failed";
                lblStatus.ForeColor = Color.Red;
            }
            else
            {
                lblStatus.Text = "Folder decompression completed with errors";
                lblStatus.ForeColor = Color.Orange;
            }
            MessageBox.Show(
                "Successful: " + successful + "\n" +
                "Failed: " + failed + "\n\n" +
                details,
                "Decompression Results"
            );
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private void btnDecompress_Click(object sender, EventArgs e)
        {
            if (rbFolder.Checked)
            {
                btnDecompressFolder_Click(sender, e);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtInputPath.Text))
            {
                MessageBox.Show("Please select a compressed file first.");
                return;
            }
            lblStatus.Text = "Processing...";
            lblStatus.ForeColor = Color.Black;
            lblStatus.Refresh();
            ProcessResult result = backend.DecompressFile(txtInputPath.Text, txtOutputPath.Text);

            if (result.Success)
            {
                lblStatus.Text = "Decompression successful";
                lblStatus.ForeColor = Color.Green;
                MessageBox.Show(
                    "Decompression successful!\n" + result.Output,
                    "Success"
                );
            }
            else
            {
                lblStatus.Text = "Decompression failed";
                lblStatus.ForeColor = Color.Red;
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
