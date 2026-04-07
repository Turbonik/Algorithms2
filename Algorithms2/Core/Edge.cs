using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithms2.Core
{
    public interface INode
    {
        bool IsLeaf { get; set; }
    }
    public class Edge
    {
        public INode From;
        public INode To;
        public int Start;
        public int End;

        public int Length => End - Start + 1;
    }
}

