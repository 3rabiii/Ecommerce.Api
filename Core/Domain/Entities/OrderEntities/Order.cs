namespace Domain.Entities.OrderEntities;
using shippingAddress = Domain.Entities.OrderEntities.Address;
public class Order:BaseEntity<Guid>
{
    public Order()
    {
    }

    public Order(string userEmail, shippingAddress address, DeliveryMethod deliveryMethod, int subTotal)
    {
        UserEmail = userEmail;
        Address = address;
        DeliveryMethod = deliveryMethod;
        SubTotal = subTotal;
    }


    public string UserEmail { get; set; }
    public shippingAddress Address { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }=new List<OrderItem>();
    public OrderPaymentStatus OrderPaymentStatus { get; set; }=  OrderPaymentStatus.Pending;
    public DateTimeOffset OrderDate { get; set; }=DateTimeOffset.Now;
    public DeliveryMethod DeliveryMethod { get; set; }
    public int DeliveryMethodId { get; set; }
    public int SubTotal { get; set; }
    public string paymentIntedId { get; set; } = string.Empty;

}