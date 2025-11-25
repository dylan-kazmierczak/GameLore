using System;
using System.ComponentModel.DataAnnotations;

namespace GameLore.Models
{
    public class EditHistory
    {
        public int Id { get; set; }

        public int ArticleId { get; set; }
        public Article Article { get; set; }

        public DateTime Date { get; set; }

        [MaxLength(200)]
        public string Editor { get; set; }

        [MaxLength(500)]
        public string Note { get; set; }
    }
}
