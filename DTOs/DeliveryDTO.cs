using EStore.Entities;

namespace EStore.DTOs;

public class DeliveryDTO
{
    public int StandardDays { get; set; }
    public decimal StandardFee {get; set;}
    //public List<StateEntity>? States { get; set; }
}