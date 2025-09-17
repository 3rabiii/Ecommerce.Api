namespace Domain.Entities.OrderEntities;

public class DeliveryMethod:BaseEntity<int>
{
    public DeliveryMethod()
    {
    }

    public DeliveryMethod(string shortName, string description, decimal price, string deliverTime)
    {
        ShortName = shortName;
        Description = description;
        Price = price;
        DeliverTime = deliverTime;
    }

    public string ShortName { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string DeliverTime { get; set; } // within a day
}