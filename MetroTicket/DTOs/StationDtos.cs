using System.ComponentModel.DataAnnotations;

namespace MetroTicket.DTOs;

public class CreateStationRequest
{
    [Required(ErrorMessage = "English station name is required")]
    [StringLength(150, ErrorMessage = "English name cannot exceed 150 characters")]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bangla station name is required")]
    [StringLength(150, ErrorMessage = "Bangla name cannot exceed 150 characters")]
    public string NameBn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Distance is required")]
    [Range(0, 9999.99, ErrorMessage = "Distance must be between 0 and 9999.99 km")]
    public decimal DistanceKm { get; set; }

    public bool Status { get; set; } = true;
}
