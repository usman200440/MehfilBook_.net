using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FYP__MehfilBook_.Models
{
    public class Roles
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(10)")]  // Store enum as a string
        public String RoleName { get; set; }

        public virtual ICollection<Users> Users { get; set; }
    }
}
