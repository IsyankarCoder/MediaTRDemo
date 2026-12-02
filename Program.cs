using MediatR;
using MediaTRDemo.Commands;
using MediaTRDemo.Entity;
using MediaTRDemo.Infrastructure.Data;
using MediaTRDemo.Infrastructure.Repositories;
using MediaTRDemo.Infrastructure.UnitofWork;
using MediaTRDemo.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediaTRDemo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            var builder = new ConfigurationBuilder()
                         .SetBasePath(Directory.GetCurrentDirectory())
                         //.SetBasePath(AppContext.BaseDirectory)
                        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                        .AddUserSecrets<Program>();

            IConfiguration configuration = builder.Build();

            Console.WriteLine("Reading Logging values...");
            var appSettings = configuration.GetSection("Logging");
            Console.WriteLine($"AppSettings: {appSettings["LogLevel:Default"]}");

            Console.WriteLine(configuration.GetValue<int>("StarterCountValue"));

            Console.WriteLine(configuration.GetValue<string>("User:Name"));

            Console.WriteLine("my script: " + configuration.GetValue<string>("MySecretKey"));




            var services = new ServiceCollection();
            services.AddLogging();
            services.AddMediatR(configuration =>
                configuration.RegisterServicesFromAssembly(typeof(Program).Assembly));

            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IRepository<Order>, OrderRepository>();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                //options.UseSqlServer("connectionString" + ";TrustServerCertificate=true;");
                options.UseSqlServer(configuration.GetConnectionString("Db1"));
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            });
            services.AddScoped<IUnitOfWork>(sp =>
                                            sp.GetRequiredService<ApplicationDbContext>());

            //services.AddDbContext<>


            var serviceProvider  = services.BuildServiceProvider();
            var mediator = serviceProvider.GetRequiredService<IMediator>();

            Console.WriteLine("MediaTR Initialized");

           /* var handler = serviceProvider
                                .GetRequiredService<IRequestHandler<CreateOrderCommand, int>>();

            var a = await handler.Handle(new CreateOrderCommand("Service Providerdan çağrıldı", 55), cancellationToken: default);*/

            var productId = await mediator.Send(new CreateOrderCommand("Laptop55", 2));

            Console.WriteLine($"Product ID :{productId}");


            var fetchProduct = await mediator.Send(new GetProductByIdQuery(productId));

            Console.WriteLine($"Fetched ProductId : {fetchProduct.Id} ,Product: {fetchProduct.Name} , PRice : {fetchProduct.Price}");

            Console.ReadLine();

        }
    }
}
