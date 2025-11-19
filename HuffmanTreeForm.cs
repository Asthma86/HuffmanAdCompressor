using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace HuffmanCompressor
{
    public class HuffmanTreeForm : Form
    {
        static HuffmanTreeForm()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private readonly AdaptiveHuffman _huffman;

        public HuffmanTreeForm(AdaptiveHuffman huffman)
        {
            _huffman = huffman ?? throw new ArgumentNullException(nameof(huffman));

            Text = "Генерация дерева...";
            Width = 800;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            this.Load += (s, e) =>
            {
                GenerateGraphvizImage();
                this.Close();
            };
        }

        private void GenerateGraphvizImage()
        {
            string dot = BuildDotGraph();
            string dotPath = Path.GetTempFileName() + ".dot";
            string pngPath = Path.ChangeExtension(dotPath, ".png");

            File.WriteAllText(dotPath, dot);

            var psi = new ProcessStartInfo
            {
                FileName = @"D:\Program Files\Graphviz\bin\dot.exe",  
                Arguments = $"-Tpng \"{dotPath}\" -o \"{pngPath}\"",
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var process = Process.Start(psi);
            process?.WaitForExit(15000);

            if (File.Exists(pngPath))
            {
                Process.Start(new ProcessStartInfo(pngPath) { UseShellExecute = true });
            }
            else
            {
                MessageBox.Show("Не удалось создать PNG. Проверьте путь к dot.exe", "Ошибка");
            }
        }

        private string BuildDotGraph()
        {
            var sb = new StringBuilder();
            sb.AppendLine("digraph HuffmanTree {");
            sb.AppendLine("    rankdir=TB;");
            sb.AppendLine("    node [shape=circle, style=filled, fontname=\"Consolas\", fontsize=14];");
            sb.AppendLine("    edge [fontname=\"Consolas\", fontsize=18, penwidth=3];");
            sb.AppendLine("    bgcolor=white;");

            //таблица кодов
            sb.AppendLine("    subgraph cluster_codes {");
            sb.AppendLine("        label=\"Таблица кодов (по частоте)\";");
            sb.AppendLine("        style=filled; color=lightyellow; fontsize=16;");

            var codeList = new List<(byte b, string code, int weight)>();
            foreach (var pair in _huffman.seen)
            {
                var path = new List<bool>();
                var node = pair.Value;
                while (node.Parent != null)
                {
                    path.Add(node == node.Parent.Right);
                    node = node.Parent;
                }
                path.Reverse();
                string code = string.Concat(path.Select(b => b ? "1" : "0"));
                codeList.Add((pair.Key, code, pair.Value.Weight));
            }

            var topCodes = codeList.OrderByDescending(x => x.weight).Take(40).ToList();

            foreach (var item in topCodes)
            {
                string ch = (item.b >= 32 && item.b <= 126) ? ((char)item.b).ToString() :
                            item.b >= 128 ? Encoding.GetEncoding(1251).GetString(new[] { item.b }) : "·";
                sb.AppendLine($"        code{item.b} [label=\"{ch} ({item.b}) = {item.code}\\nW:{item.weight}\", shape=box, fillcolor=lightgreen];");
            }
            sb.AppendLine("    }");

            TraverseNode(_huffman.root, sb); //дерево

            sb.AppendLine("}");
            return sb.ToString();
        }

        private void TraverseNode(AdaptiveNode node, StringBuilder sb)
        {
            if (node == null) return;

            string nodeId = $"n{node.GetHashCode():X8}";

            string label = "";
            string color = "lightgray";

            if (node.IsNyt)
            {
                label = "NYT";
                color = "pink";
            }
            else if (node.Symbol.HasValue)
            {
                byte b = node.Symbol.Value;
                string ch = (b >= 32 && b <= 126) ? ((char)b).ToString() :
                            b >= 128 ? Encoding.GetEncoding(1251).GetString(new[] { b }) : "·";
                label = $"{ch}\\n({b})\\nW:{node.Weight}";
                color = "lightblue";
            }
            else
            {
                label = $"W:{node.Weight}";
            }

            if (node.Order > 0)
                label += $"\\nOrd:{node.Order}";

            sb.AppendLine($"    {nodeId} [label=\"{label}\", fillcolor={color}];");

            if (node.Left != null)
            {
                string leftId = $"n{node.Left.GetHashCode():X8}";
                TraverseNode(node.Left, sb);
                sb.AppendLine($"    {nodeId} -> {leftId} [label=\"0\", color=blue, fontcolor=blue];");
            }

            if (node.Right != null)
            {
                string rightId = $"n{node.Right.GetHashCode():X8}";
                TraverseNode(node.Right, sb);
                sb.AppendLine($"    {nodeId} -> {rightId} [label=\"1\", color=red, fontcolor=red];");
            }
        }
    }
}