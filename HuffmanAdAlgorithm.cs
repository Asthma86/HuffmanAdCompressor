using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HuffmanCompressor
{
    public class AdaptiveNode
    {
        public byte? Symbol { get; set; }
        public int Weight { get; set; }
        public AdaptiveNode Parent { get; set; }
        public AdaptiveNode Left { get; set; }
        public AdaptiveNode Right { get; set; }

        public AdaptiveNode(byte? symbol = null, int weight = 0)
        {
            Symbol = symbol;
            Weight = weight;
        }

        public bool IsZeroNode => Symbol == null;
        public bool IsLeaf => Left == null && Right == null;
    }

    public class AdaptiveHuffman
    {
        private AdaptiveNode root;
        private AdaptiveNode zeroNode;
        private readonly Dictionary<byte, AdaptiveNode> symbolToNode;

        public AdaptiveHuffman()
        {
            symbolToNode = new Dictionary<byte, AdaptiveNode>();
            zeroNode = new AdaptiveNode(null, 0);
            root = zeroNode;
        }

        public void EncodeByte(byte symbol, BitWriter writer)
        {
            var path = new List<bool>();

            if (symbolToNode.TryGetValue(symbol, out AdaptiveNode node))
            {
                GetPathToNode(node, path);
            }
            else
            {
                GetPathToNode(zeroNode, path);
                writer.WriteBits(GetByteBits(symbol));
                AddNewSymbol(symbol);
                return;
            }

            foreach (bool bit in path)
                writer.WriteBit(bit);

            UpdateTree(node);
        }

        public byte DecodeByte(BitReader reader)
        {
            AdaptiveNode current = root;

            while (!current.IsLeaf)
            {
                bool bit = reader.ReadBit();
                current = bit ? current.Right : current.Left;

                if (current == null)
                    throw new InvalidDataException("Повреждённый поток: null узел");
            }

            if (current.IsZeroNode)
            {
                byte symbol = reader.ReadByte(); //8 бит
                AddNewSymbol(symbol);
                UpdateTree(symbolToNode[symbol]);
                return symbol;
            }
            else
            {
                byte symbol = current.Symbol.Value;
                UpdateTree(current);
                return symbol;
            }
        }

        private void GetPathToNode(AdaptiveNode node, List<bool> path)
        {
            var current = node;
            while (current != root)
            {
                path.Add(current == current.Parent.Left ? false : true);
                current = current.Parent;
            }
            path.Reverse();
        }

        private void AddNewSymbol(byte symbol)
        {
            var newZero = new AdaptiveNode(null, 0);
            var newLeaf = new AdaptiveNode(symbol, 1);

            newLeaf.Parent = zeroNode;
            newZero.Parent = zeroNode;

            zeroNode.Left = newLeaf;
            zeroNode.Right = newZero;
            zeroNode.Weight = 1;

            symbolToNode[symbol] = newLeaf;
            zeroNode = newZero;
        }

        private void UpdateTree(AdaptiveNode node)
        {
            while (node != null)
            {
                node.Weight++;

                var sibling = GetSibling(node);
                if (sibling != null && sibling.Weight < node.Weight && !sibling.IsZeroNode)
                {
                    SwapWithSibling(node, sibling);
                }

                node = node.Parent;
            }
        }

        private AdaptiveNode GetSibling(AdaptiveNode node)
        {
            if (node.Parent == null) return null;
            return node.Parent.Left == node ? node.Parent.Right : node.Parent.Left;
        }

        private void SwapWithSibling(AdaptiveNode node, AdaptiveNode sibling)
        {
            var nodeParent = node.Parent;
            var siblingParent = sibling.Parent;

            if (nodeParent.Left == node) nodeParent.Left = sibling;
            else nodeParent.Right = sibling;

            if (siblingParent.Left == sibling) siblingParent.Left = node;
            else siblingParent.Right = node;

            var temp = node.Parent;
            node.Parent = sibling.Parent;
            sibling.Parent = temp;
        }

        private static IEnumerable<bool> GetByteBits(byte b)
        {
            for (int i = 7; i >= 0; i--)
                yield return (b & (1 << i)) != 0;
        }

        public static void Compress(string inputPath, string outputPath)
        {
            var huffman = new AdaptiveHuffman();
            using var input = new FileStream(inputPath, FileMode.Open);
            using var output = new FileStream(outputPath, FileMode.Create);
            using var writer = new BitWriter(output);
            //записываем размер исходного файла (в байтах) как 8 байтовое число
            long originalSize = input.Length;
            byte[] sizeBytes = BitConverter.GetBytes(originalSize);
            foreach (byte b in sizeBytes)
                writer.WriteBits(GetByteBits(b));

            byte[] buffer = new byte[4096];
            int bytesRead;
            while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                for (int i = 0; i < bytesRead; i++)
                    huffman.EncodeByte(buffer[i], writer);
            }
            writer.Flush();
        }

        public static void Decompress(string inputPath, string outputPath)
        {
            var huffman = new AdaptiveHuffman();
            using var input = new FileStream(inputPath, FileMode.Open);
            using var output = new FileStream(outputPath, FileMode.Create);
            using var reader = new BitReader(input);

            //читаем размер исходного файла (8 байт)
            byte[] sizeBytes = new byte[8];
            for (int i = 0; i < 8; i++)
            {
                sizeBytes[i] = reader.ReadByte(); //используем ReadByte, который читает 8 бит
            }
            long originalSize = BitConverter.ToInt64(sizeBytes, 0);
            //декодируем ровно originalSize байт
            for (long i = 0; i < originalSize; i++)
            {
                byte symbol = huffman.DecodeByte(reader);
                output.WriteByte(symbol);
            }
        }
    }

    public class BitWriter : IDisposable
    {
        private readonly Stream stream;
        private byte currentByte;
        private int bitCount;

        public BitWriter(Stream stream) => this.stream = stream;

        public void WriteBit(bool bit)
        {
            if (bit) currentByte |= (byte)(1 << (7 - bitCount));
            bitCount++;
            if (bitCount == 8)
            {
                stream.WriteByte(currentByte);
                currentByte = 0;
                bitCount = 0;
            }
        }

        public void WriteBits(IEnumerable<bool> bits)
        {
            foreach (bool bit in bits) WriteBit(bit);
        }

        public void Flush()
        {
            if (bitCount > 0)
            {
                stream.WriteByte(currentByte);
                currentByte = 0;
                bitCount = 0;
            }
        }

        public void Dispose() => Flush();
    }

    public class BitReader : IDisposable
    {
        private readonly Stream stream;
        private byte currentByte;
        private int bitPos = 8; //8 = нужно загрузить новый байт
        private bool isEof = false;

        public BitReader(Stream stream)
        {
            this.stream = stream;
        }

        public bool ReadBit()
        {
            if (isEof) throw new EndOfStreamException();

            if (bitPos == 8)
            {
                int b = stream.ReadByte();
                if (b == -1)
                {
                    isEof = true;
                    throw new EndOfStreamException();
                }
                currentByte = (byte)b;
                bitPos = 0;
            }

            bool bit = (currentByte & (1 << (7 - bitPos))) != 0;
            bitPos++;
            return bit;
        }

        public byte ReadByte()
        {
            byte result = 0;
            for (int i = 7; i >= 0; i--)
            {
                if (ReadBit())
                    result |= (byte)(1 << i);
            }
            return result;
        }

        public void Dispose() { }
    }
}