using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediaTRDemo.Event
{
    public record OrderPlacedEvent(string OrderId, string ProductId, int Quantitiy)
        : INotification;

}
