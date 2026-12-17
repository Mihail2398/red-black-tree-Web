using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace red_black_tree_Web
{
    public enum NodeColor {Red , Black}


    public class Node
    {
        public int Value { get; set; }
        public NodeColor Color { get; set; }
        public Node? Left { get; set; }
        public Node? Right { get; set; }

        [JsonIgnore]
        public Node? Parent { get; set; }

        public Node (int value) 
        {  
            Value = value;
            Color = NodeColor.Red;
        }


    }
}
