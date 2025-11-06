using Application;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Sorters
{
    public class RuleSorter : ISorter<Rule>
    {
        public void Apply(ref IQueryable<Rule> collection, string field, Direction direction)
        {
            if (string.Equals(field, "name", StringComparison.OrdinalIgnoreCase))
            {
                collection = direction == Direction.Ascending ?
                    collection.OrderBy(_ => _.Name) :
                    collection.OrderByDescending(_ => _.Name);
            }
            else if (string.Equals(field, "uniqueNumber", StringComparison.OrdinalIgnoreCase))
            {
                collection = direction == Direction.Ascending ?
                    collection.OrderBy(_ => _.UniqueNumber) :
                    collection.OrderByDescending(_ => _.UniqueNumber);
            }
            else if (string.Equals(field, "IsQuantityAssignable", StringComparison.OrdinalIgnoreCase))
            {
                collection = direction == Direction.Ascending ?
                    collection.OrderBy(_ => _.IsQuantityAssignable) :
                    collection.OrderByDescending(_ => _.IsQuantityAssignable);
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
            else
            {
                collection = direction == Direction.Ascending ?
                    collection.OrderBy(_ => _.Id) :
                    collection.OrderByDescending(_ => _.Id);
            }
        }
    }
}
