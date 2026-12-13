using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderItemDtoP(int ProductId, int Quantity);
    public record OrderItemDtoG(string ProductName, int Quantity);



}
