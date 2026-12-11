namespace MetroTicket.Options;

public class FareSettings
{
    public const string SectionName = "FareSettings";

    public decimal MinimumFare { get; set; } = 20m;
    public decimal PerKmRate { get; set; } = 5m;
}
