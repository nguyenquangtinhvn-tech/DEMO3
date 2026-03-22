using DEMO3.Models;
using System.ComponentModel.DataAnnotations;

namespace DEMO3.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string? CategoryName { get; set; }
        public virtual ICollection<Book>? Books { get; set; }
    }
}