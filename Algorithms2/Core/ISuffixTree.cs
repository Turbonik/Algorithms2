using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithms2.Core
{
    namespace Algorithms2.Core
    {
        public interface ISuffixTree
        {
            void InsertSuffix(int startIndex);
            void Traverse();        
            int InternalNodes { get; }
            double AverageEdges { get; }
        }
    }

}
