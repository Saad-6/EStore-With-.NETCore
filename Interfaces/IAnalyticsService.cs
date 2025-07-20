using EStore.DTOs;
using EStore.Models;

namespace EStore.Interfaces;

public interface IAnalyticsService
{
    Task<AnalyticsDTO> GetAnalyticsAsync(TimeLine? timeLine = TimeLine.Weekly, DateTime? from = null, DateTime? to = null);
}