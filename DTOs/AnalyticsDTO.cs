using EStore.Entities;
using EStore.Models;

namespace EStore.DTOs;

public class AnalyticsDTO
{
    public TimeLine? TimeLine { get; set; } =  Models.TimeLine.Daily;
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    
    public int TotalOrders { get; set; } = 0;
    public decimal AverageOrderValue { get; set; } = 0;
    public decimal TotalRevenue { get; set; } = 0;// Sum of totals?
    public decimal TotalProfit { get; set; } = 0; // Sum of profits?
    public int TotalCustomers { get; set; } = 0;
    public int NewCustomers { get; set; } = 0;
    public List<SalesByCategory>? SalesByCategories { get; set; }
    public List<OrderEntity>? RecentOrders {get; set;}
}

public class SalesByCategory
{
    public string CategoryName{get; set;}
    public int Orders {get; set;} = 0;
}
