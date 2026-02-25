using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsTest
{
    internal class Node
    {
        public int value { get; set; }
        public Node next { get; set; }
        public Node(int val = 0, Node next = null)
        {
            this.value = val;
            this.next = next;
        }
    }
}
