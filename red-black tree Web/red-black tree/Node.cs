using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace red_black_tree_console
{
    public enum NodeColor {Red , Black}


    internal class Node
    {
        public int Value { get; set; }
        public NodeColor Color { get; set; }
        public Node? Left { get; set; }
        public Node? Right { get; set; }
        public Node? Parent { get; set; }

        public Node (int value) 
        {  
            Value = value;
            Color = NodeColor.Red;
        }


    }
}
