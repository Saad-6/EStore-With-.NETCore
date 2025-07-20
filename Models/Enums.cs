
namespace EStore.Models;

public enum Operation
{
    Add,
    Update
}
public enum TimeLine
{
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Yearly = 4
}
public enum GridType
{
    Featured = 1,
    Latest = 2,
    MostPopular = 3,
    Category = 4,
    Search = 5
}
public enum SectionType
{
    Grid = 1,
    Blog = 2,
    Carousel = 3,
    Review = 4,
    Html = 5,
    Form = 6,
    Mixed = 7 // For sections with multiple component types
}
public enum PageType
{
    BlogPost = 0,
    StaticPage = 1,
    HomePage = 2,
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