using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class RuleCreateDto
    {
        public string Name { get; set; }
        public string UniqueNumber { get; set; }
        public bool IsQuantityAssignable { get; set; }
    }
}
