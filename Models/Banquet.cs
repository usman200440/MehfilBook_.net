using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP__MehfilBook_.Models
{
    public class Banquet
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int b_id { get; set; }

        [Required(ErrorMessage = "Banquet name is required.")]
        [MinLength(3, ErrorMessage = "Banquet name must be at least 3 characters long.")]
        public string BanquetName { get; set; }

        [Required(ErrorMessage = "Location required hai.")]
        [RegularExpression(@"^.+,\s*[A-Za-z\s]+$", ErrorMessage = "Wrong Location Format. Example: 'abc lawn , City name'")]
        public string Location { get; set; }


        [Required]
        [Range(50, int.MaxValue, ErrorMessage = "Capacity must be at least 50.")]
        public int Capacity { get; set; }

        public string isActive { get; set; } = "Active";

        [Required]
        public string type { get; set; }

        [Required]
        [Range(5, int.MaxValue, ErrorMessage = "Tax must be at least 5%.")]
        public int Tax { get; set; }

        [Required]
        [Range(10000, int.MaxValue, ErrorMessage = "Rates must be at least 10000.")]
        public int rates { get; set; }

        [ForeignKey("Users")]
        public int UserId { get; set; }
        public Users Users { get; set; }

        public ICollection<BanquetImages> BanquetImages { get; set; }

        public ICollection<Quotations> Quotations { get; set; }

    }
}
