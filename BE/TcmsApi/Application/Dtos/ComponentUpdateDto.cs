using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class ComponentUpdateDto
    {
        public string Title { get; set; }
        public int? Quantity { get; set; }
        public string? Comment { get; set; }
    }
}
