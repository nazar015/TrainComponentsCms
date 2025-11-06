using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public interface ISorter<T>
    {
        public void Apply(ref IQueryable<T> collection, string field, Direction direction);
    }
}
