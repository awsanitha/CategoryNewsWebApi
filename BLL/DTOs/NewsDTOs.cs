using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class NewsDTOs
    {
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
    }
}
