using Microsoft.AspNetCore.Identity;
using NewsFlow.Data;
using System.ComponentModel.DataAnnotations;

namespace NewsFlow.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public int ArticleId { get; set; }
        public Article Article { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }   

        [Required, StringLength(1000)]
        public string Text { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
