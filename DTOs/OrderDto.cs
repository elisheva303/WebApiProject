using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderDtoGet(int Id,DateOnly Date,int TotalPrice,ICollection<OrderItemDtoG> Products,string userName);
    public record OrderDtoPost(int orderId,DateOnly Date,int TotalPrice,int UserId,ICollection<OrderItemDtoP> Products);
}
