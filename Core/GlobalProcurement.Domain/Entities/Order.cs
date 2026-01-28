using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Domain.Entities.Common;

public class Order : BaseEntity
{
    public string UserId { get; set; }
    public string OrderNumber { get; set; }

    public decimal TotalPrice { get; set; }

    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string PaymentMethod { get; set; }
    public Admin? User {  get; set; }
    public List<OrderItem> OrderItems { get; set; }
}
