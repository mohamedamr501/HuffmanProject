namespace HuffmanGUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            rbFile = new RadioButton();
            rbFolder = new RadioButton();
            txtInputPath = new TextBox();
            btnBrowse = new Button();
            txtOutputPath = new TextBox();
            btnOutputBrowse = new Button();
            lblOutput = new Label();
            Compress = new Button();
            button2 = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(178, 22);
            label1.Name = "label1";
            label1.Size = new Size(440, 54);
            label1.TabIndex = 0;
            label1.Text = "Huffman compression";
            label1.Click += label1_Click;
            // 
            // rbFile
            // 
            rbFile.AutoSize = true;
            rbFile.BackColor = Color.Snow;
            rbFile.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbFile.Location = new Point(445, 117);
            rbFile.Name = "rbFile";
            rbFile.Size = new Size(63, 32);
            rbFile.TabIndex = 1;
            rbFile.Text = "File";
            rbFile.UseVisualStyleBackColor = false;
            rbFile.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // rbFolder
            // 
            rbFolder.AutoSize = true;
            rbFolder.Checked = true;
            rbFolder.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbFolder.Location = new Point(285, 117);
            rbFolder.Name = "rbFolder";
            rbFolder.Size = new Size(89, 32);
            rbFolder.TabIndex = 2;
            rbFolder.TabStop = true;
            rbFolder.Text = "Folder";
            rbFolder.UseVisualStyleBackColor = true;
            // 
            // txtInputPath
            // 
            txtInputPath.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInputPath.Location = new Point(214, 178);
            txtInputPath.Name = "txtInputPath";
            txtInputPath.ReadOnly = true;
            txtInputPath.Size = new Size(500, 34);
            txtInputPath.TabIndex = 3;
            // 
            // btnBrowse
            // 
            btnBrowse.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowse.Location = new Point(38, 162);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(150, 67);
            btnBrowse.TabIndex = 4;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtOutputPath
            // 
            txtOutputPath.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOutputPath.Location = new Point(214, 296);
            txtOutputPath.Name = "txtOutputPath";
            txtOutputPath.ReadOnly = true;
            txtOutputPath.Size = new Size(500, 34);
            txtOutputPath.TabIndex = 5;
            // 
            // btnOutputBrowse
            // 
            btnOutputBrowse.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOutputBrowse.Location = new Point(43, 284);
            btnOutputBrowse.Name = "btnOutputBrowse";
            btnOutputBrowse.Size = new Size(150, 58);
            btnOutputBrowse.TabIndex = 6;
            btnOutputBrowse.Text = "Browse";
            btnOutputBrowse.UseVisualStyleBackColor = true;
            btnOutputBrowse.Click += btnOutputBrowse_Click;
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOutput.Location = new Point(38, 253);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(155, 28);
            lblOutput.TabIndex = 7;
            lblOutput.Text = "Output Location";
            // 
            // Compress
            // 
            Compress.BackColor = Color.Red;
            Compress.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Compress.ForeColor = SystemColors.ButtonHighlight;
            Compress.Location = new Point(528, 386);
            Compress.Name = "Compress";
            Compress.Size = new Size(146, 51);
            Compress.TabIndex = 8;
            Compress.Text = "Decompress";
            Compress.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Blue;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(315, 386);
            button2.Name = "button2";
            button2.Size = new Size(146, 51);
            button2.TabIndex = 9;
            button2.Text = "Compress";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.OliveDrab;
            lblStatus.Location = new Point(66, 397);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(127, 28);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status: Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(765, 462);
            Controls.Add(lblStatus);
            Controls.Add(button2);
            Controls.Add(Compress);
            Controls.Add(lblOutput);
            Controls.Add(btnOutputBrowse);
            Controls.Add(txtOutputPath);
            Controls.Add(btnBrowse);
            Controls.Add(txtInputPath);
            Controls.Add(rbFolder);
            Controls.Add(rbFile);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "humman compression system";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RadioButton rbFile;
        private RadioButton rbFolder;
        private TextBox txtInputPath;
        private Button btnBrowse;
        private TextBox txtOutputPath;
        private Button btnOutputBrowse;
        private Label lblOutput;
        private Button Compress;
        private Button button2;
        private Label lblStatus;
    }
}
