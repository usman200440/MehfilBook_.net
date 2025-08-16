using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FYP__MehfilBook_.Models
{
    public class DiscountCoupons
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CouponID { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [Range(1, double.MaxValue)]
        public decimal DiscountValue { get; set; } // Fixed or % - decide in logic layer

        [Required]
        public DateTime ExpiryDate { get; set; }

        public string isValid { get; set; } = "valid";

        public ICollection<Quotations> Quotations { get; set; }

    }

}
