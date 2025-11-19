namespace HuffmanCompressor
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
            lblFilePath = new Label();
            btnSelectFile = new Button();
            btnCompress = new Button();
            progressBar1 = new ProgressBar();
            btnDecompress = new Button();
            btnShowTree = new Button();
            SuspendLayout();
            // 
            // lblFilePath
            // 
            lblFilePath.AutoSize = true;
            lblFilePath.Location = new Point(51, 37);
            lblFilePath.Name = "lblFilePath";
            lblFilePath.Size = new Size(93, 15);
            lblFilePath.TabIndex = 0;
            lblFilePath.Text = "Выберите файл";
            // 
            // btnSelectFile
            // 
            btnSelectFile.Location = new Point(51, 72);
            btnSelectFile.Name = "btnSelectFile";
            btnSelectFile.Size = new Size(115, 23);
            btnSelectFile.TabIndex = 1;
            btnSelectFile.Text = "Выбрать файл";
            btnSelectFile.UseVisualStyleBackColor = true;
            btnSelectFile.Click += btnSelectFile_Click;
            // 
            // btnCompress
            // 
            btnCompress.Location = new Point(51, 118);
            btnCompress.Name = "btnCompress";
            btnCompress.Size = new Size(75, 23);
            btnCompress.TabIndex = 2;
            btnCompress.Text = "Сжать";
            btnCompress.UseVisualStyleBackColor = true;
            btnCompress.Click += btnCompress_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(198, 118);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(100, 23);
            progressBar1.TabIndex = 3;
            // 
            // btnDecompress
            // 
            btnDecompress.Location = new Point(354, 120);
            btnDecompress.Margin = new Padding(2, 1, 2, 1);
            btnDecompress.Name = "btnDecompress";
            btnDecompress.Size = new Size(81, 22);
            btnDecompress.TabIndex = 4;
            btnDecompress.Text = "Разжать";
            btnDecompress.UseVisualStyleBackColor = true;
            btnDecompress.Click += btnDecompress_Click;
            // 
            // btnShowTree
            // 
            btnShowTree.Location = new Point(180, 160);
            btnShowTree.Name = "btnShowTree";
            btnShowTree.Size = new Size(131, 23);
            btnShowTree.TabIndex = 5;
            btnShowTree.Text = "Показать дерево";
            btnShowTree.UseVisualStyleBackColor = true;
            btnShowTree.Click += btnShowTree_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowTree);
            Controls.Add(btnDecompress);
            Controls.Add(progressBar1);
            Controls.Add(btnCompress);
            Controls.Add(btnSelectFile);
            Controls.Add(lblFilePath);
            Name = "Form1";
            Text = "Huffman Adaptive Compressor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFilePath;
        private Button btnSelectFile;
        private Button btnCompress;
        private ProgressBar progressBar1;
        private Button btnDecompress;
        private Button btnShowTree;
    }
}
