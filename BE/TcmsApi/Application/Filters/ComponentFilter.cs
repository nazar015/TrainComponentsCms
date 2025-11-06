using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Filters
{
    public class ComponentFilter : DefaultFilter
    {
        public int? Id { get; set; }
        public string? Type { get; set; }
        public int? RuleId { get; set; }
    }
}
