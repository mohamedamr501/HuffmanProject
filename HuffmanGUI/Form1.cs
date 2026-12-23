using System.Diagnostics;
using System.IO;

namespace HuffmanGUI
{
    public partial class Form1 : Form
    {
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
            // Check if the user selected a file
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a file first.");
                return;
            }

            // Get the selected file path
            string inputFile = txtFilePath.Text;

            // Get the path of the C++ application
            string exePath = @"D:\youssef\Data structure\GUI huffman project\x64\Debug\Application.exe";

            // Check if the EXE exists
            if (!File.Exists(exePath))
            {
                MessageBox.Show("Cannot find Application.exe");
                return;
            }

            // Run the compression program
            Process.Start(new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = $"-c \"{inputFile}\"",
                UseShellExecute = false,
                CreateNoWindow = true
            });

            MessageBox.Show("Compression command executed!");
        }

    }
}

