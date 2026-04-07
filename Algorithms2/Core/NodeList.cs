using System.Collections.Generic;

namespace Algorithms2.Core
{
    public class NodeList : INode
    {
        public bool IsLeaf { get; set; }
        public List<Edge> Edges = new List<Edge>();
    }
}
