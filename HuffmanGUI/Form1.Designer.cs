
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
            SuspendLayout();
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(338, 203);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(94, 29);
            btnBrowse.TabIndex = 0;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(87, 166);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(125, 27);
            txtFilePath.TabIndex = 1;
            // 
            // btnCompress
            // 
            btnCompress.Location = new Point(281, 258);
            btnCompress.Name = "btnCompress";
            btnCompress.Size = new Size(94, 29);
            btnCompress.TabIndex = 2;
            btnCompress.Text = "Compress";
            btnCompress.UseVisualStyleBackColor = true;
            btnCompress.Click += btnCompress_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCompress);
            Controls.Add(txtFilePath);
            Controls.Add(btnBrowse);
            Name = "Form1";
            Text = "Huffman Compression";
            ResumeLayout(false);
            PerformLayout();
        }

        private Button btnBrowse;
        private TextBox txtFilePath;
        private Button btnCompress;
    }
}
