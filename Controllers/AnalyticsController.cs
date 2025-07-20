
using EStore.DTOs;
using EStore.Interfaces;
using EStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace EStore.Controllers;

[Route("api/[controller]")]
[ApiController]

public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analytics;
    public AnalyticsController(IAnalyticsService analytics)
    {
        _analytics = analytics;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAnalytics(
        [FromQuery] TimeLine timeLine = TimeLine.Weekly,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var analytics = await _analytics.GetAnalyticsAsync(timeLine, startDate, endDate);
        return Ok(analytics);
        
    }
 
    
}