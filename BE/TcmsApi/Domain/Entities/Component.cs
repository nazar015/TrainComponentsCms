using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Component
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public int? Quantity { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        [MaxLength(250)]
        public string? Comment { get; set; }
        [NotMapped]
        public string UniqueNumber { get; set; }

        public int RuleId { get; set; }
        [ForeignKey("RuleId")]
        public Rule? Rule { get; set; }
    }
}
