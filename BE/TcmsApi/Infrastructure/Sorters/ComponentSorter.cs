using Application;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Sorters
{
    public class ComponentSorter : ISorter<Component>
    {
        public void Apply(ref IQueryable<Component> collection, string field, Direction direction)
        {
            if (string.Equals(field, "title", StringComparison.OrdinalIgnoreCase))
            {
                collection = direction == Direction.Ascending ?
                    collection.OrderBy(_ => _.Title) :
                    collection.OrderByDescending(_ => _.Title);
            }
            else if (string.Equals(field, "createdOn", StringComparison.OrdinalIgnoreCase))
            {
                collection = direction == Direction.Ascending ?
                    collection.OrderBy(_ => _.CreatedOn) :
                    collection.OrderByDescending(_ => _.CreatedOn);
            }
            else if (string.Equals(field, "updatedOn", StringComparison.OrdinalIgnoreCase))
            {
                collection = direction == Direction.Ascending ?
                   collection.OrderBy(_ => _.UpdatedOn) :
                   collection.OrderByDescending(_ => _.UpdatedOn);
            }
            else if (string.Equals(field, "quantity", StringComparison.OrdinalIgnoreCase))
            {
                collection = direction == Direction.Ascending ?
                   collection.OrderBy(_ => _.Quantity) :
                   collection.OrderByDescending(_ => _.Quantity);
            }
            else
            {
                collection = direction == Direction.Ascending ?
                    collection.OrderBy(_ => _.Id) :
                    collection.OrderByDescending(_ => _.Id);
            }
        }
    }
}
