namespace Domain.Entities.OrderEntities;

public class ProductInOrderItem
{
    public ProductInOrderItem()
    {
    }

    public ProductInOrderItem(int productId, string productName, string prodcutUrl)
    {
        ProductId = productId;
        ProductName = productName;
        ProdcutUrl = prodcutUrl;
    }

    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProdcutUrl { get; set; }
}