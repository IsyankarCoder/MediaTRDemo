using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MediaTRDemo.Commands;
using MediaTRDemo.Queries;

namespace MediaTRDemo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddMediatR(configuration =>
                configuration.RegisterServicesFromAssembly(typeof(Program).Assembly));

            var serviceProvider  = services.BuildServiceProvider();
            var mediator = serviceProvider.GetRequiredService<IMediator>();

            Console.WriteLine("MediaTR Initialized");

            var handler = serviceProvider
                                .GetRequiredService<IRequestHandler<CreateOrderCommand, string>>();

            var a = await handler.Handle(new CreateOrderCommand("Service Providerdan çağrıldı", 55), cancellationToken: default);

            var orderId = await mediator.Send(new CreateOrderCommand("LAptop55", 2));

            Console.WriteLine($"Order ID :{orderId}");


            var fetchOrder = await mediator.Send(new GetOrderByIdQuery(orderId));

            Console.WriteLine($"Fetched Order : {fetchOrder.OrderId} ,Product: {fetchOrder.ProductId} , Quantity : {fetchOrder.Quantity}");

            Console.ReadLine();

        }
    }
}
