using EStore.DTOs;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;

namespace EStore.Services;

public class Analytics : IAnalyticsService
{
    private readonly IAltDataContext _dataContext;
    private readonly IOrderRepository _orderService;
    
    public Analytics(IAltDataContext altDataContext, IOrderRepository orderService)
    {
        _dataContext = altDataContext;
        _orderService = orderService;
    }
    public async Task<AnalyticsDTO> GetAnalyticsAsync(TimeLine? timeLine = TimeLine.Weekly, DateTime? from = null, DateTime? to = null)
    {
        var orderQuery = _dataContext.Orders.AsQueryable();
        var now = DateTime.UtcNow;

        var fromDate = from ?? GetStartDateFromTimeLine(timeLine ?? TimeLine.Weekly);
        var toDate = to?.Date.AddDays(1) ?? now;  // Add 1 day to include full end date
        orderQuery = orderQuery.Where(o => o.Created >= fromDate && o.Created < toDate);

        orderQuery = orderQuery.Where(o => o.Created >= fromDate && o.Created <= toDate);
        
        var totalOrders = await orderQuery.CountAsync();
        var totalRevenue = await orderQuery.SumAsync(m => m.Total);
        var totalProfit = await orderQuery.SumAsync(m => m.Profit);
        var totalCustomers = await _dataContext.Users.CountAsync();
        var newCustomers = await _dataContext.Users
            .Where(o => o.SignUpDate >= fromDate && o.SignUpDate <= toDate)
            .CountAsync();
        var (recentOrders,count) = await _orderService.GetSimpleOrders();

        //await Task.WhenAll(orderCountTask, revenueTask, profitTask, totalCustomersTask, newCustomersTask, recentOrdersTask);
        var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;
        
        var analytics =  new AnalyticsDTO
        {
            TimeLine = timeLine,
            From = fromDate,
            To = toDate,
            TotalOrders =  totalOrders,
            TotalRevenue = totalRevenue,
            TotalProfit = totalProfit,
            AverageOrderValue = averageOrderValue,
            TotalCustomers = totalCustomers,
            NewCustomers = newCustomers,
            RecentOrders = recentOrders,
            
        };
        
        var query = 
            from o in _dataContext.Orders
            where o.Created >= fromDate && o.Created <= toDate

            join ci in _dataContext.CartItems on o.Id equals ci.OrderEntityId
            join p in _dataContext.Products on ci.ProductId equals p.Id
            join c in _dataContext.Categories on p.CategoryId equals c.Id

            group o by c.Name into g

            select new SalesByCategory
            {
                CategoryName = g.Key,
                Orders = g.Select(x => x.Id).Distinct().Count()
            };
        analytics.SalesByCategories = await query.ToListAsync();
        
        return analytics;
    }

    
    private DateTime GetStartDateFromTimeLine(TimeLine timeLine)
    {
        var now = DateTime.UtcNow;
        return timeLine switch
        {
            TimeLine.Daily => now.Date,
            TimeLine.Weekly => now.Date.AddDays(-(int)now.DayOfWeek),
            TimeLine.Monthly => new DateTime(now.Year, now.Month, 1),
            TimeLine.Yearly => new DateTime(now.Year, 1, 1),
            _ => now.Date
        };
    }

}