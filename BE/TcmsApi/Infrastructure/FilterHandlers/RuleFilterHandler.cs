using Application;
using Application.Filters;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Infrastructure.FilterHandlers
{
    public class RuleFilterHandler : IFilterHandler<Rule, DefaultFilter>
    {
        public void Apply(ref IQueryable<Rule> collection, DefaultFilter filter)
        {
            if (!string.IsNullOrWhiteSpace(filter?.Search))
            {
                collection = collection.Where(_ => _.Id.ToString().Contains(filter.Search)
                    || _.Name.Contains(filter.Search)
                    || _.UniqueNumber.Contains(filter.Search)
                    || (_.CreatedOn != null && _.CreatedOn.ToString().Contains(filter.Search))
                    || (_.UpdatedOn != null && _.UpdatedOn.ToString().Contains(filter.Search)));
            }
        }
    }
}
