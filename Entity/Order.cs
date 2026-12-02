using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Entity
{
    public class Order {
      public Guid OrderId { get; set; }

      public virtual Product Product { get; set; }
      public Guid ProductId { get; set; }
      public int Quantity { get; set; }
    
    }
}
