using Application;
using Application.Filters;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Infrastructure.FilterHandlers
{
    public class ComponentFilterHandler : IFilterHandler<Component, ComponentFilter>
    {
        public void Apply(ref IQueryable<Component> collection, ComponentFilter filter)
        {
            if (filter?.Id != null && filter?.Id > 0)
            {
                collection = collection.Where(_ => _.Id == filter.Id);
            }

            if (!string.IsNullOrWhiteSpace(filter?.Type))
            {
                collection = collection.Where(_ => _.Rule!.Name == filter.Type);
            }

            if (filter?.RuleId != null && filter?.RuleId > 0)
            {
                collection = collection.Where(_ => _.RuleId == filter.RuleId);
            }

            if (!string.IsNullOrWhiteSpace(filter?.Search))
            {
                collection = collection.Where(_ => _.Id.ToString().Contains(filter.Search)
                || _.Title.Contains(filter.Search)
                || _.Rule!.UniqueNumber.Contains(filter.Search)
                || (_.Comment != null && _.Comment.Contains(filter.Search))
                || (_.CreatedOn != null && _.CreatedOn.ToString().Contains(filter.Search))
                || (_.UpdatedOn != null && _.UpdatedOn.ToString().Contains(filter.Search)));
            }
        }
    }
}
