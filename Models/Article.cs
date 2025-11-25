using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GameLore.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(250)]
        public string Title { get; set; }

        public string? Content { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        [MaxLength(200)]
        public string? Author { get; set; }

        public DateTime Updated { get; set; }

        public DateTime Created { get; set; } = DateTime.UtcNow;

        public ICollection<EditHistory> History { get; set; } = new List<EditHistory>();
    }
}