using System;

namespace Algorithms2.Core
{
    public class NodeArray : INode
    {
        public bool IsLeaf { get; set; }
        public Edge[] Next;

        public NodeArray(int alphabetSize)
        {
            Next = new Edge[alphabetSize];
        }
    }
}
