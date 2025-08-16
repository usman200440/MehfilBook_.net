using FYP__MehfilBook_.Migrations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FYP__MehfilBook_.Models
{
    public class Quotations
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int QuotationID { get; set; }

        [ForeignKey("Users")]
        public int CustomerID { get; set; }
        public Users Users { get; set; }

        [ForeignKey("Banquet")]
        public int BanquetID { get; set; }
        public Banquet Banquet { get; set; }

        [ForeignKey("Package")]
        public int? PackageID { get; set; }
        public Package FoodPackages { get; set; }

        [ForeignKey("DiscountCoupons")]
        public int? CouponID { get; set; }
        public DiscountCoupons DiscountCoupons { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int GuestsCount { get; set; }

        [Required]
        public decimal Banquet_rates { get; set; }

        [Required]
        public decimal? Vendor_Rates { get; set; } = 0;

        [Required]
        public decimal Banquet_Tax { get; set; }

        [Required]
        public decimal? Vendor_Tax { get; set; } = 0;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string Status { get; set; } = "unpaid";
    }

}
