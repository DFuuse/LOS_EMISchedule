using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        [Required]
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        [Required(ErrorMessage ="Add subject")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public string Description { get; set; }

        [Required]
        public string TicketStatus { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
