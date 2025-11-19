using System;
using System.IO;
using System.Windows.Forms;

namespace HuffmanCompressor
{
    public partial class Form1 : Form
    {
        private string selectedFilePath;
        private string selectedCompressedPath;

        private AdaptiveHuffman lastCompressedTree;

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
                    progressBar1.Style = ProgressBarStyle.Marquee;

                    lastCompressedTree = AdaptiveHuffman.CompressAndReturnTree(selectedFilePath, dlg.FileName);

                    progressBar1.Style = ProgressBarStyle.Continuous;
                    progressBar1.Value = 100;

                    MessageBox.Show("Сжатие завершено!\n\nТеперь нажми кнопку «Показать дерево» ↓",
                                  "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сжатии: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDecompress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedCompressedPath)) return;

            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Текст (*.txt)|*.txt|Все файлы (*.*)|*.*";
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

                    MessageBox.Show("Разжатие успешно завершено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при разжатии: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnShowTree_Click(object sender, EventArgs e)
        {
            if (lastCompressedTree == null)
            {
                MessageBox.Show("Сначала нужно сжать файл, чтобы построить дерево",
                              "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var treeForm = new HuffmanTreeForm(lastCompressedTree);
            treeForm.Show(); 
        }

    }
}