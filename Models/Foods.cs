using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FYP__MehfilBook_.Models
{
    public class Foods
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        [Required]
        public string food_name { get; set; }

        [Required]
        public int qty { get; set; }

        public int packageId { get; set; }  // ✅ Rename this to match EF's expectation

        [ForeignKey("packageId")]
        public Package package { get; set; }
    }
}
