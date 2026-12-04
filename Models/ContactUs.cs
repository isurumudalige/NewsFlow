using NewsFlow.Data;
using System.ComponentModel.DataAnnotations;

namespace NewsFlow.Models
{
    public class ContactUs
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = string.Empty;
        [Required ,StringLength(50)]
        public string Title { get; set; } = string.Empty;
        [Required, StringLength(2000)]
        public string Description { get; set; }= string.Empty;
        public string Status { get; set; }  = "New";

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
       
        public string? Category { get; set; }
        [StringLength(4000)]
        public string? DraftReply { get; set; }

        public string? Priority { get; set; }
        public string? ApprovedByUserId { get; set; }
        public DateTime? SentAt { get; set; }


    }
}
