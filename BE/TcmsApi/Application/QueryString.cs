using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class QueryString<TFilter>
    {
        public int Page { get; set; }
        public int Size { get; set; }
        public string SortField { get; set; }
        public Direction Order { get; set; }
        public TFilter? Filter { get; set; }
    }
}
