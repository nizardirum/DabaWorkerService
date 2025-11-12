using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using DabaWorkerService;

var builder = Host.CreateApplicationBuilder(args);

// Configure for Windows Service
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "Daba INR latest record transfer.";
});

// Add your background service
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();

