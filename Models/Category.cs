using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GameLore.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}