using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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

        private Node Minimum(Node node)
        {
            while (node.Left != null)
            {
                node = node.Left;
            }
            return node;
        }

        private void Transplant(Node u, Node? v)
        {
            if (u.Parent == null)
                Root = v;
            else if (u == u.Parent.Left)
                u.Parent.Left = v;
            else
                u.Parent.Right = v;

            if (v != null)
                v.Parent = u.Parent;
        }

        private bool IsBlack(Node? node) => node == null || node.Color == NodeColor.Black;

        public bool Delete (int value)
        {
            Node? target = Search(value);
            if (target == null) return false;
            Node removed = target;
            NodeColor removedOriginalColor = removed.Color;
            Node? child;
            Node? parent;

            if (target.Left == null)
            {
                child = target.Right;
                parent = target.Parent;
                Transplant (target, target.Right);
            }
            else if (target.Right == null)
            {
                child = target.Left;
                parent = target.Parent;
                Transplant(target, target.Left);
            }
            else
            {
                removed = Minimum(target.Right);
                removedOriginalColor = removed.Color;
                child = removed.Right;

                if (removed.Parent == target)
                {
                    parent = removed;
                }
                else
                {
                    parent = removed.Parent;
                    Transplant(removed , removed.Right);
                    removed.Right = target.Right;
                    removed.Right.Parent = removed;
                }

                Transplant(target, removed);
                removed.Left = target.Left;
                removed.Left.Parent = removed;
                removed.Color = target.Color;
            }

            if (removedOriginalColor == NodeColor.Black)
            {
                FixDelete(child, parent);
            }
            return true;

        }

        private void FixDelete(Node? child, Node? parent)
        {
            while (child != Root && IsBlack(child) && parent != null)
            {
                if (child == parent.Left)
                {
                    Node? sibling = parent.Right;

                    if (sibling == null)
                    {
                        child = parent;
                        parent = child.Parent;
                        continue;
                    }
                    if (sibling.Color == NodeColor.Red)
                    {
                        sibling.Color = NodeColor.Black;
                        parent.Color = NodeColor.Red;
                        RotateLeft(parent);
                        sibling = parent.Right;
                        if (sibling == null)
                        {
                            child = parent;
                            parent = child.Parent;
                            continue;
                        } 
                    }

                    if (IsBlack(sibling.Left) && IsBlack(sibling.Right))
                    {
                        sibling.Color = NodeColor.Red;
                        child = parent;
                        parent = child.Parent;
                    }
                    else
                    {
                        if (IsBlack(sibling.Right))
                        {
                            if (sibling.Left != null)
                            {
                                sibling.Left.Color = NodeColor.Black;
                            }

                            sibling.Color = NodeColor.Red;
                            RotateRight(sibling);
                            sibling = parent.Right;
                        }

                        if (sibling != null)
                        {
                            sibling.Color = parent.Color;
                            if (sibling.Right != null)
                            {
                                sibling.Right.Color = NodeColor.Black;
                            }
                        }

                        parent.Color = NodeColor.Black;
                        RotateLeft(parent);
                        child = Root;
                        parent = null;

                    }
                }
                else
                {
                    Node? sibling = parent.Left;

                    if (sibling == null)
                    {
                        child = parent;
                        parent = child.Parent;
                        continue;
                    }

                    if (sibling.Color == NodeColor.Red)
                    {
                        sibling.Color = NodeColor.Black;
                        parent.Color = NodeColor.Red;
                        RotateRight(parent);
                        sibling = parent.Left;
                        if (sibling == null)
                        {
                            child = parent;
                            parent = child.Parent;
                            continue;
                        }
                    }

                    if (IsBlack(sibling.Left) && IsBlack(sibling.Right))
                    {
                        sibling.Color = NodeColor.Red;
                        child = parent;
                        parent = child.Parent;
                    }
                    else
                    {
                        if (IsBlack(sibling.Left))
                        {
                            if (sibling.Right != null)
                                sibling.Right.Color = NodeColor.Black;
                            sibling.Color = NodeColor.Red;
                            RotateLeft(sibling);
                            sibling = parent.Left;
                        }

                       
                        if (sibling != null)
                        {
                            sibling.Color = parent.Color;
                            if (sibling.Left != null)
                                sibling.Left.Color = NodeColor.Black;
                        }
                        parent.Color = NodeColor.Black;
                        RotateRight(parent);
                        child = Root;
                        parent = null;
                    }
                }
            
            }
            if (child != null)
                child.Color = NodeColor.Black;

        }


    }

}
