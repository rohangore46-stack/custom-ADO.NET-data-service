using System.ComponentModel.DataAnnotations;

namespace CustomADODataService.Models;

public class Order
{
    [Required, StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public List<OrderItem> Items { get; set; } = new();
}
