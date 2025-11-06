using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class ComponentReadDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int? Quantity { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? Comment { get; set; }
        /// <summary>
        /// Corresponds to Rule.Name
        /// </summary>
        public string ComponentType { get; set; }
        public string UniqueNumber { get; set; }
    }
}
