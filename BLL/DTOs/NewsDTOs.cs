using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DAL.Models;

namespace BLL.DTOs
{
    public class NewsDTOs
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Description { get; set; } = string.Empty;

        public int CID { get; set; }

        [Required]
        public int Data { get; set; }

        [ForeignKey("CID")]
        public virtual Category? Category { get; set; }
    }
}
