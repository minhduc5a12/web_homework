using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirst.Models.DataModels
{
    [Table("Categories")]
    public class Category
    {
        [Display(Name = "Mã loại")]
        public int CategoryId { get; set; }

        [Display(Name = "Tên loại")]
        [StringLength(100)]
        public string? CategoryName { get; set; }

        public virtual ICollection<Book> Books { get; set; }

        public Category()
        {
            Books = new HashSet<Book>();
        }
    }
}
