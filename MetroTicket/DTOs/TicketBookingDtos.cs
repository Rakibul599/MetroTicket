
using MetroTicket.Enums;
using System.ComponentModel.DataAnnotations;

namespace MetroTicket.DTOs;
public class BookTicketRequest
{
    [Required(ErrorMessage = "Origin station is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Select a valid origin station")]
    public int OriginStationId { get; set; }

    [Required(ErrorMessage = "Destination station is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Select a valid destination station")]
    public int DestinationStationId { get; set; }

    [Required(ErrorMessage = "Fare amount is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Enter a valid fare amount")]
    public int FareAmount { get; set; }

    [Required(ErrorMessage = "Payment method is required")]
    [EnumDataType(typeof(PaymentMethod), ErrorMessage = "Invalid payment method")]
    public int PaymentMethod { get; set; }
}

public class BookTicketResponse
{
    public long Id { get; set; }
    public string TicketCode { get; set; } = string.Empty;
    public int OriginStationId { get; set; }
    public string OriginStationNameBn { get; set; } = string.Empty;
    public int DestinationStationId { get; set; }
    public string DestinationStationNameBn { get; set; } = string.Empty;
    public int FareAmount { get; set; }
    public int PaymentMethod { get; set; }
    public DateTime CreationTime { get; set; }
    public string Message { get; set; } = string.Empty;
}
