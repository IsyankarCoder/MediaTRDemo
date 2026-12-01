using MediatR;
using MediaTRDemo.Event;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.EventHandler
{
    public class EmailNotificationHandler 
        : INotificationHandler<OrderPlacedEvent>
    {
        public async Task Handle(OrderPlacedEvent notification,
                                 CancellationToken cancellationToken)
        {
            Console.WriteLine($"Email sent for Order : {notification.OrderId}");
            return;
        }
    }
}
