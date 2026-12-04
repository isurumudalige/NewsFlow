namespace NewsFlow.Models
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public bool IsConfirmed {  get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public string ConfirmationToken { get; set; } = string.Empty;
        public DateTime TokenCreatedAt { get; set; }
        public DateTime Created { get; set; } = DateTime.Now; 

    }
}
