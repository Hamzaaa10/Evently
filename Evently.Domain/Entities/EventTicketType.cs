using Evently.Domain.Entities;

public class EventTicketType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public int Capacity { get; set; }
    public int ReservedQuantity { get; set; }
    public int SoldQuantity { get; set; }

    public int EventId { get; set; }
    public Event Event { get; set; } = null!;
}