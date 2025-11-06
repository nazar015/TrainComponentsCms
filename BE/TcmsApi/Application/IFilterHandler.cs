using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public interface IFilterHandler<TCollection, TFilter>
    {
        public void Apply(ref IQueryable<TCollection> collection, TFilter filter);
    }
}
