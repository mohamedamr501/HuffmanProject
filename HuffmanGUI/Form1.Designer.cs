
namespace HuffmanGUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnBrowse = new Button();
            txtFilePath = new TextBox();
            btnCompress = new Button();
            btnBrowseFolder = new Button();
            btnCompressFolder = new Button();
            btnDecompress = new Button();
            SuspendLayout();
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(289, 205);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(94, 29);
            btnBrowse.TabIndex = 0;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(342, 148);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(125, 27);
            txtFilePath.TabIndex = 1;
            // 
            // btnCompress
            // 
            btnCompress.Location = new Point(289, 258);
            btnCompress.Name = "btnCompress";
            btnCompress.Size = new Size(94, 29);
            btnCompress.TabIndex = 2;
            btnCompress.Text = "Compress";
            btnCompress.UseVisualStyleBackColor = true;
            btnCompress.Click += btnCompress_Click;
            // 
            // btnBrowseFolder
            // 
            btnBrowseFolder.Location = new Point(440, 205);
            btnBrowseFolder.Name = "btnBrowseFolder";
            btnBrowseFolder.Size = new Size(113, 29);
            btnBrowseFolder.TabIndex = 3;
            btnBrowseFolder.Text = "Browse Folder";
            btnBrowseFolder.UseVisualStyleBackColor = true;
            btnBrowseFolder.Click += btnBrowseFolder_Click;
            // 
            // btnCompressFolder
            // 
            btnCompressFolder.Location = new Point(427, 258);
            btnCompressFolder.Name = "btnCompressFolder";
            btnCompressFolder.Size = new Size(144, 29);
            btnCompressFolder.TabIndex = 4;
            btnCompressFolder.Text = "Compress Folder";
            btnCompressFolder.UseVisualStyleBackColor = true;
            btnCompressFolder.Click += btnCompressFolder_Click;
            // 
            // btnDecompress
            // 
            btnDecompress.Location = new Point(360, 322);
            btnDecompress.Name = "btnDecompress";
            btnDecompress.Size = new Size(94, 29);
            btnDecompress.TabIndex = 5;
            btnDecompress.Text = "Decompress";
            btnDecompress.UseVisualStyleBackColor = true;
            btnDecompress.Click += btnDecompress_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDecompress);
            Controls.Add(btnCompressFolder);
            Controls.Add(btnBrowseFolder);
            Controls.Add(btnCompress);
            Controls.Add(txtFilePath);
            Controls.Add(btnBrowse);
            Name = "Form1";
            Text = "Huffman Compression";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnBrowse;
        private TextBox txtFilePath;
        private Button btnCompress;
        private Button btnBrowseFolder;
        private Button btnCompressFolder;
        private Button btnDecompress;
    }
}
