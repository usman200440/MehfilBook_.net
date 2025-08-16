using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FYP__MehfilBook_.Models
{
    public class Invoices
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int InvoiceID { get; set; }

        [ForeignKey("SaleOrders")]
        public int OrderID { get; set; }
        public SaleOrders SaleOrders { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal RemainingAmount { get; set; }

        public string PaidStatus { get; set; } = "unpaid";
    }

}
