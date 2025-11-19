using System;
using System.Collections.Generic;
using System.IO;

namespace HuffmanCompressor
{
    public class AdaptiveNode
    {
        public byte? Symbol { get; set; }
        public int Weight { get; set; }
        public AdaptiveNode Parent { get; set; }
        public AdaptiveNode Left { get; set; }
        public AdaptiveNode Right { get; set; }
        public int Order { get; set; }

        public AdaptiveNode(byte? symbol = null, int weight = 0, int order = 0)
        {
            Symbol = symbol;
            Weight = weight;
            Order = order;
        }

        public bool IsNyt => Symbol == null && Weight == 0 && Left == null && Right == null;
        public bool IsLeaf => Left == null && Right == null && Symbol != null;
    }

    public class AdaptiveHuffman
    {
        public AdaptiveNode root;
        public AdaptiveNode nyt;
        private int order;
        public Dictionary<byte, AdaptiveNode> seen;

        public AdaptiveHuffman()
        {
            order = 512;
            seen = new Dictionary<byte, AdaptiveNode>();
            root = new AdaptiveNode(null, 0, order);
            nyt = root;
        }

        public void EncodeByte(byte symbol, BitWriter writer)
        {
            var path = new List<bool>();
            if (seen.TryGetValue(symbol, out var node))
            {
                GetPathToNode(node, path);
                foreach (bool bit in path)
                    writer.WriteBit(bit);
                Update(node);
            }
            else
            {
                GetPathToNode(nyt, path);
                foreach (bool bit in path)
                    writer.WriteBit(bit);
                writer.WriteBits(GetByteBits(symbol));
                Insert(symbol);
            }
        }

        public byte DecodeByte(BitReader reader)
        {
            var current = root;
            while (!current.IsLeaf && !current.IsNyt)
            {
                bool bit = reader.ReadBit();
                current = bit ? current.Right : current.Left;
                if (current == null)
                    throw new InvalidDataException("Повреждённый поток: null узел");
            }

            if (current.IsNyt)
            {
                byte symbol = reader.ReadByte();
                Insert(symbol);
                return symbol;
            }
            else
            {
                byte symbol = current.Symbol.Value;
                Update(current);
                return symbol;
            }
        }

        private void GetPathToNode(AdaptiveNode node, List<bool> path)
        {
            var current = node;
            while (current.Parent != null)
            {
                path.Add(current == current.Parent.Right); //true = 1, false = 0
                current = current.Parent;
            }
            path.Reverse();
        }

        private void Insert(byte symbol)
        {
            AdaptiveNode newLeaf; 

            if (nyt == root)
            {
                order--;
                nyt = new AdaptiveNode(null, 0, order);
                order--;
                newLeaf = new AdaptiveNode(symbol, 1, order);

                root.Left = nyt;
                root.Right = newLeaf;
                nyt.Parent = root;
                newLeaf.Parent = root;
                seen[symbol] = newLeaf;
                root.Weight = 1;
                return;
            }

            var spawn = nyt;
            var newExt = new AdaptiveNode(null, 0, spawn.Order);
            newExt.Parent = spawn.Parent;

            if (spawn.Parent.Left == spawn)
                spawn.Parent.Left = newExt;
            else
                spawn.Parent.Right = newExt;

            order--;
            nyt = new AdaptiveNode(null, 0, order);
            order--;
            newLeaf = new AdaptiveNode(symbol, 0, order); 

            newExt.Left = nyt;
            newExt.Right = newLeaf;
            nyt.Parent = newExt;
            newLeaf.Parent = newExt;
            seen[symbol] = newLeaf;

            Update(newExt);
        }

        private void Update(AdaptiveNode node)
        {
            while (node != null)
            {
                var largest = FindLargestOrder(node.Weight);
                if (largest != null && largest != node && largest != node.Parent && !IsAncestor(node, largest))
                {
                    Swap(node, largest);
                }
                node.Weight++;
                node = node.Parent;
            }
        }

        private AdaptiveNode FindLargestOrder(int weight)
        {
            AdaptiveNode maxNode = null;
            var stack = new Stack<AdaptiveNode>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                var n = stack.Pop();
                if (n.Weight == weight)
                {
                    if (maxNode == null || n.Order > maxNode.Order)
                        maxNode = n;
                }
                if (n.Right != null) stack.Push(n.Right);
                if (n.Left != null) stack.Push(n.Left);
            }
            return maxNode;
        }

        private bool IsAncestor(AdaptiveNode ancestor, AdaptiveNode node)
        {
            var current = node.Parent;
            while (current != null)
            {
                if (current == ancestor) return true;
                current = current.Parent;
            }
            return false;
        }

        private void Swap(AdaptiveNode n1, AdaptiveNode n2)
        {
            if (n1 == n2 || n1.Parent == null || n2.Parent == null) return;

            var p1 = n1.Parent;
            var p2 = n2.Parent;

            if (p1.Left == n1) p1.Left = n2; else p1.Right = n2;
            if (p2.Left == n2) p2.Left = n1; else p2.Right = n1;

            var tempParent = n1.Parent;
            n1.Parent = n2.Parent;
            n2.Parent = tempParent;

            var tempOrder = n1.Order;
            n1.Order = n2.Order;
            n2.Order = tempOrder;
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

            byte[] sizeBytes = BitConverter.GetBytes(input.Length);
            foreach (byte b in sizeBytes)
                writer.WriteBits(GetByteBits(b));

            var buffer = new byte[4096];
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

            var sizeBytes = new byte[8];
            for (int i = 0; i < 8; i++)
                sizeBytes[i] = reader.ReadByte();
            long originalSize = BitConverter.ToInt64(sizeBytes, 0);

            for (long i = 0; i < originalSize; i++)
            {
                byte symbol = huffman.DecodeByte(reader);
                output.WriteByte(symbol);
            }
        }
        public static AdaptiveHuffman CompressAndReturnTree(string inputPath, string outputPath)
        {
            var huffman = new AdaptiveHuffman();

            using var input = new FileStream(inputPath, FileMode.Open);
            using var output = new FileStream(outputPath, FileMode.Create);
            using var writer = new BitWriter(output);

            byte[] sizeBytes = BitConverter.GetBytes(input.Length);
            foreach (byte b in sizeBytes)
                writer.WriteBits(GetByteBits(b));

            var buffer = new byte[8192];
            int bytesRead;
            while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                for (int i = 0; i < bytesRead; i++)
                    huffman.EncodeByte(buffer[i], writer);
            }
            writer.Flush();

            return huffman; 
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
            if (++bitCount == 8)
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
        private int bitPos = 8;
        private bool isEof = false;

        public BitReader(Stream stream) => this.stream = stream;

        public bool ReadBit()
        {
            if (isEof) throw new EndOfStreamException();
            if (bitPos == 8)
            {
                int b = stream.ReadByte();
                if (b == -1) { isEof = true; throw new EndOfStreamException(); }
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
                if (ReadBit())
                    result |= (byte)(1 << i);
            return result;
        }

        public void Dispose() { }
    }
}