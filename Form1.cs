using System;
using System.IO;
using System.Windows.Forms;

namespace HuffmanCompressor
{
    public partial class Form1 : Form
    {
        private string selectedFilePath;        
        private string selectedCompressedPath;  

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Все файлы (*.*)|*.*";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(dlg.FileName).ToLower();
                if (ext == ".ahuff")
                {
                    selectedCompressedPath = dlg.FileName;
                    selectedFilePath = null;
                    lblFilePath.Text = "Готов к разжатию: " + Path.GetFileName(dlg.FileName);
                    btnCompress.Enabled = false;
                    btnDecompress.Enabled = true;
                }
                else
                {
                    selectedFilePath = dlg.FileName;
                    selectedCompressedPath = null;
                    lblFilePath.Text = "Готов к сжатию: " + Path.GetFileName(dlg.FileName);
                    btnCompress.Enabled = true;
                    btnDecompress.Enabled = false;
                }
            }
        }

        private void btnCompress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath)) return;

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Adaptive Huffman (*.ahuff)|*.ahuff";
            dlg.FileName = Path.GetFileNameWithoutExtension(selectedFilePath) + ".ahuff";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    progressBar1.Value = 0;
                    AdaptiveHuffman.Compress(selectedFilePath, dlg.FileName);
                    progressBar1.Value = 100;
                    MessageBox.Show("Сжатие завершено.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        private void btnDecompress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedCompressedPath)) return;

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Текст (*.txt)|*.txt";
            dlg.FileName = Path.GetFileNameWithoutExtension(selectedCompressedPath) + "_restored.txt";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    progressBar1.Value = 0;
                    progressBar1.Style = ProgressBarStyle.Marquee;

                    AdaptiveHuffman.Decompress(selectedCompressedPath, dlg.FileName);

                    progressBar1.Style = ProgressBarStyle.Continuous;
                    progressBar1.Value = 100;
                    MessageBox.Show("Разжатие завершено.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}