using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FYP__MehfilBook_.Models
{
    public class Package
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int person { get; set; }

        [Required]
        [Range(10000, int.MaxValue, ErrorMessage = "Rates must be at least 10000.")]
        public int price { get; set; }

        [Required]
        [Range(5, int.MaxValue, ErrorMessage = "Tax must be at least 5%.")]
        public int Tax { get; set; }
        public string IsActive { get; set; } = "Active";

        [ForeignKey("Users")]
        public int UserID { get; set; }

        public Users User { get; set; }
        public ICollection<Foods> Foods { get; set; }
        public ICollection<Quotations> Quotations { get; set; }

    }
}
