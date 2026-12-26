using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class CheckoutRequest
{
    public Guid RequestId { get; set; }
    public int? CustomerId { get; set; }
    public decimal? CashReceived { get; set; }
    [Required] public List<CheckoutItem> Items { get; set; } = [];
}

public sealed class CheckoutItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal ExpectedUnitPrice { get; set; }
}
