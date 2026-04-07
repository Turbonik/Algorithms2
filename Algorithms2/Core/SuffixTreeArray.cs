using System;
using Algorithms2.Core;
using Algorithms2.Core.Algorithms2.Core;

namespace Algorithms2.Core
{
    public class SuffixTreeArray : ISuffixTree
    {
        private readonly string S;
        private readonly int N;
        private readonly int AlphabetSize;
        private readonly NodeArray Root;

        public int InternalNodes { get; private set; }
        public double AverageEdges { get; private set; }

        public SuffixTreeArray(string s, int alphabetSize = 256)
        {
            S = s;
            N = s.Length;
            AlphabetSize = alphabetSize;
            Root = new NodeArray(AlphabetSize);
        }

        public void InsertSuffix(int startIndex)
        {
            NodeArray current = Root;
            int pos = startIndex;

            while (pos < N)
            {
                char c = S[pos];
                Edge e = current.Next[c];

                if (e == null)
                {
                    var leaf = new NodeArray(AlphabetSize) { IsLeaf = true };
                    current.Next[c] = new Edge
                    {
                        From = current,
                        To = leaf,
                        Start = pos,
                        End = N - 1
                    };
                    return;
                }

                int k = 0;
                while (e.Start + k <= e.End && pos + k < N &&
                       S[e.Start + k] == S[pos + k])
                {
                    k++;
                }

                if (e.Start + k > e.End)
                {
                    current = (NodeArray)e.To;
                    pos += k;
                    continue;
                }

                SplitEdge(current, e, pos, k);
                return;
            }
        }

        private void SplitEdge(NodeArray parent, Edge e, int pos, int k)
        {
            var mid = new NodeArray(AlphabetSize);

            var e1 = new Edge
            {
                From = parent,
                To = mid,
                Start = e.Start,
                End = e.Start + k - 1
            };

            var e2 = new Edge
            {
                From = mid,
                To = e.To,
                Start = e.Start + k,
                End = e.End
            };

            var leaf = new NodeArray(AlphabetSize) { IsLeaf = true };
            var e3 = new Edge
            {
                From = mid,
                To = leaf,
                Start = pos + k,
                End = N - 1
            };

            parent.Next[S[e1.Start]] = e1;
            mid.Next[S[e2.Start]] = e2;
            mid.Next[S[e3.Start]] = e3;
        }

        public void Traverse()
        {
            DFS(Root);
        }

        private void DFS(NodeArray node)
        {
            for (int i = 0; i < AlphabetSize; i++)
            {
                var e = node.Next[i];
                if (e != null)
                    DFS((NodeArray)e.To);
            }
        }

        public void ComputeStats()
        {
            int internalNodes = 0;
            int totalEdges = 0;

            CountStats(Root, ref internalNodes, ref totalEdges);

            InternalNodes = internalNodes;
            AverageEdges = internalNodes == 0 ? 0 : (double)totalEdges / internalNodes;
        }

        private void CountStats(NodeArray node, ref int internalNodes, ref int totalEdges)
        {
            int edges = 0;
            for (int i = 0; i < AlphabetSize; i++)
                if (node.Next[i] != null)
                    edges++;

            if (edges > 1)
            {
                internalNodes++;
                totalEdges += edges;
            }

            for (int i = 0; i < AlphabetSize; i++)
            {
                var e = node.Next[i];
                if (e != null)
                    CountStats((NodeArray)e.To, ref internalNodes, ref totalEdges);
            }
        }
    }
}
