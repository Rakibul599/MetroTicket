using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MetroTicket.Models
{
    public class BookTicket
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ticket code is required")]
        [StringLength(20, ErrorMessage = "Ticket code cannot exceed 20 characters")]
        public string TicketCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Origin station is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Select a valid origin station")]
        public int OriginStationId { get; set; }

        [ForeignKey(nameof(OriginStationId))]
        public Station? OriginStation { get; set; }

        [Required(ErrorMessage = "Destination station is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Select a valid destination station")]
        public int DestinationStationId { get; set; }

        [ForeignKey(nameof(DestinationStationId))]
        public Station? DestinationStation { get; set; }

        [Required(ErrorMessage = "Fare amount is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Enter a valid fare amount")]
        public int FareAmount { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        public int PaymentMethod { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreationTime { get; set; }

        [Display(Name = "Last Modified")]
        public DateTime ModificationTime { get; set; }
    }
}