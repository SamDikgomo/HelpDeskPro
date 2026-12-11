  
namespace HelpDeskPro.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        public string Subject { get; set; } = "";

        public string Description { get; set; } = "";

        public string RequesterName { get; set; } = "";

        public string Priority { get; set; } = "Medium";

        public string Status { get; set; } = "Open";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
