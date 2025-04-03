
namespace EStore.Models;

public enum Operation
{
    Add,
    Update
}
public enum OrderType
{
    all,
    pending,
    confirmed,
    shipped,
    delivered,
    cancelled
}
public enum LinkType
{
    customer_service,
    quick_access,
    navigation,
    footer,
    universal,
    admin
}