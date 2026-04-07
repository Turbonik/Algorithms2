using System;
using Algorithms2.Core;
using Algorithms2.Core.Algorithms2.Core;

namespace Algorithms2.Core
{
    public class SuffixTreeList : ISuffixTree
    {
        private readonly string S;
        private readonly int N;
        private readonly NodeList Root;

        public int InternalNodes { get; private set; }
        public double AverageEdges { get; private set; }

        public SuffixTreeList(string s)
        {
            S = s;
            N = s.Length;
            Root = new NodeList();
        }

        public void InsertSuffix(int startIndex)
        {
            NodeList current = Root;
            int pos = startIndex;

            while (pos < N)
            {
                char c = S[pos];
                Edge e = FindEdge(current, c);

                if (e == null)
                {
                    var leaf = new NodeList { IsLeaf = true };
                    current.Edges.Add(new Edge
                    {
                        From = current,
                        To = leaf,
                        Start = pos,
                        End = N - 1
                    });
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
                    current = (NodeList)e.To;
                    pos += k;
                    continue;
                }

                SplitEdge(current, e, pos, k);
                return;
            }
        }

        private Edge FindEdge(NodeList node, char c)
        {
            foreach (var e in node.Edges)
                if (S[e.Start] == c)
                    return e;
            return null;
        }

        private void SplitEdge(NodeList parent, Edge e, int pos, int k)
        {
            var mid = new NodeList();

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

            var leaf = new NodeList { IsLeaf = true };
            var e3 = new Edge
            {
                From = mid,
                To = leaf,
                Start = pos + k,
                End = N - 1
            };

            parent.Edges.Remove(e);
            parent.Edges.Add(e1);
            mid.Edges.Add(e2);
            mid.Edges.Add(e3);
        }

        public void Traverse()
        {
            DFS(Root);
        }

        private void DFS(NodeList node)
        {
            node.Edges.Sort((a, b) => S[a.Start].CompareTo(S[b.Start]));

            foreach (var e in node.Edges)
                DFS((NodeList)e.To);
        }

        public void ComputeStats()
        {
            int internalNodes = 0;
            int totalEdges = 0;

            CountStats(Root, ref internalNodes, ref totalEdges);

            InternalNodes = internalNodes;
            AverageEdges = internalNodes == 0 ? 0 : (double)totalEdges / internalNodes;
        }

        private void CountStats(NodeList node, ref int internalNodes, ref int totalEdges)
        {
            int edges = node.Edges.Count;

            if (edges > 1)
            {
                internalNodes++;
                totalEdges += edges;
            }

            foreach (var e in node.Edges)
                CountStats((NodeList)e.To, ref internalNodes, ref totalEdges);
        }
    }
}
