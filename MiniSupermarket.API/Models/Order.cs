namespace MiniSupermarket.API.Models;

public class Order
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTimeOffset SoldAt { get; set; }
    public ICollection<OrderDetail> Details { get; set; } = new List<OrderDetail>();
}
