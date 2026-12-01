using MediatR;
using MediaTRDemo.Event;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.EventHandler
{
    public class InventoryUpdateHandler 
        : INotificationHandler<OrderPlacedEvent>
    {
        public  async Task Handle(OrderPlacedEvent notification, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Inventory updated for Product: {notification.ProductId}");
            return;
        }
    }
}
