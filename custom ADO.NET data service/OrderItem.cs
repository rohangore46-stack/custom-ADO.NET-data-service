using System.ComponentModel.DataAnnotations;

namespace CustomADODataService.Models;

public class OrderItem
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
