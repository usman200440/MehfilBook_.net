using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP__MehfilBook_.Models
{
    public class BanquetImages
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("Banquet")]
        public int Banquet_Id { get; set; }

        public Banquet Banquet { get; set; }
    }
}
