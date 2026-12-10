using System.ComponentModel.DataAnnotations;

namespace MetroTicket.Models
{
    public class Station
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "English station name is required")]
        [StringLength(150,ErrorMessage = "English name cannot exceed 150 characters")]
        public string NameEn { get; set; }=string.Empty;
        [Required(ErrorMessage = "Bangla station name is required")]
        [StringLength(150, ErrorMessage = "Bangla name cannot exceed 150 characters")]
        public string NameBn { get; set; }=string.Empty;
        [Required(ErrorMessage = "Distance is required")]
        public decimal DistanceKm { get; set; }
        public bool Status { get; set; }
        public int Version { get; set; }
        public DateTime CreationTime {  get; set; }
        public DateTime ModificationTime { get; set; }
    }
}
