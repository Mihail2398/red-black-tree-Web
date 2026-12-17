using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace red_black_tree_Web 
{
    public class RedBlackTree
    {
        public Node? Root {  get; set; }

        public void Insert(int value)
        {
            var newNode = new Node (value);

            if (Root == null) 
            { 
                Root = newNode;
                Root.Color = NodeColor.Black;
                return;
            }

            Node? current = Root;
            Node? parent = null;

            while (current != null)
            {
                parent = current;
                current = value < current.Value ? current.Left : current.Right;

            }

            newNode.Parent = parent;
            if (value < parent!.Value)
            {
                parent.Left = newNode;
            }
            else
            {
                parent.Right = newNode;
            }

            FixInsert(newNode);

        }

        private void RotateLeft (Node parent)
        {
            Node child = parent.Right!;
            parent.Right = child.Left;

            if (child.Left != null) 
            {
                child.Left.Parent = parent;
            }

            child.Parent = parent.Parent;

            if (parent.Parent == null)
            {
                Root = child;
            }
            else if (parent == parent.Parent!.Left)
            {
                parent.Parent.Left = child;
            }
            else
            {
                parent.Parent.Right = child;
            }

            child.Left = parent; 
            parent.Parent = child;

        }

        private void RotateRight(Node parent)
        {
            Node child = parent.Left!;

            parent.Left = child.Right;

            if (child.Right != null)
            {
                child.Right.Parent = parent;
            }

            child.Parent = parent.Parent;

            if (parent.Parent == null)
            {
                Root = child;
            }
            else if (parent == parent.Parent.Left)
            {
                parent.Parent.Left = child;
            }
            else
            {
                parent.Parent.Right = child;
            }

            child.Right = parent;
            parent.Parent = child;
        }

        private void FixInsert(Node node)
        {
            while (node.Parent?.Color == NodeColor.Red)
            {
                Node parent = node.Parent;
                Node grandparent = parent.Parent!;

                if (parent == grandparent.Left)
                {
                    Node? uncle = grandparent.Right;

                    if (uncle?.Color == NodeColor.Red) 
                    {
                        parent.Color = NodeColor.Black;
                        uncle.Color = NodeColor.Black;
                        grandparent.Color = NodeColor.Red;
                        node = grandparent;
                    }
                    else
                    {
                        if (node == parent.Right)
                        { 
                            node = parent;
                            RotateLeft(node);
                            parent = node.Parent!;
                        }

                        parent.Color = NodeColor.Black;
                        grandparent.Color = NodeColor.Red;
                        RotateRight(grandparent);
                    }

                }
                else
                {
                    Node? uncle = grandparent.Left;

                    if (uncle?.Color == NodeColor.Red)
                    {
                        parent.Color = NodeColor.Black;
                        uncle.Color = NodeColor.Black;
                        grandparent.Color = NodeColor.Red;
                        node = grandparent;
                    }
                    else
                    {
                        if (node == parent.Left)
                        {
                            node = parent;
                            RotateRight(node);
                            parent = node.Parent!;
                        }

                        parent.Color = NodeColor.Black;
                        grandparent.Color = NodeColor.Red;
                        RotateLeft(grandparent);
                    }
                }


            }

            Root!.Color = NodeColor.Black;
        }


        public void Print()
        {
            if (Root == null)
            {
                Console.WriteLine("(дерево пустое)");
                return;
            }

            PrintNode(Root, "", true);
        }

        private void PrintNode(Node? node, string indent, bool isLast)
        {
            if (node == null)
                return;

            Console.Write(indent);
            Console.Write(isLast ? "└── " : "├── ");

            Console.ForegroundColor = node.Color == NodeColor.Red
                ? ConsoleColor.Red
                : ConsoleColor.White;

            Console.WriteLine($"{node.Value} ({(node.Color == NodeColor.Red ? "R" : "B")})");

            Console.ResetColor();

            string newIndent = indent + (isLast ? "    " : "│   ");

            if (node.Left != null && node.Right != null)
            {
                PrintNode(node.Left, newIndent, false);
                PrintNode(node.Right, newIndent, true);
            }
            else if (node.Left != null)
            {
                PrintNode(node.Left, newIndent, true);
            }
            else if (node.Right != null)
            {
                PrintNode(node.Right, newIndent, true);
            }
        }

        public Node? Search(int value)
        {
            Node? current = Root;
            while (current != null)
            {
                if (value == current.Value)
                {
                    return current;
                }
                current = value < current.Value ? current.Left : current.Right;

            }
            return null;
        }

        public void Clear()
        {
            Root = null;
        }

        public List<int> GetInOrder()
        {
            var result = new List<int>();
            InOrderTraversal(Root, result);
            return result;
        }

        private void InOrderTraversal(Node? node, List<int> result)
        {
            if (node == null) return;
            InOrderTraversal(node.Left, result);
            result.Add(node.Value);
            InOrderTraversal(node.Right, result);
        }

        public void GenerateRandom(int count)
        {
            var rnd = new Random();
            for (int i = 0; i < count; i++)
            {
                Insert(rnd.Next(1, 100));
            }
        }


    }
    
}
