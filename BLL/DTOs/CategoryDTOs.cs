using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class CategoryDTOs
    {
        [Key] 
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

      
    }
}
