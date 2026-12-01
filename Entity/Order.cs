using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Entity
{
    public record Order(string OrderId, string ProductId, int Quantity);
}
