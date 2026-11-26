using CVParser;
using CVParser.Application;
using CVParser.Infrastructure.Database;
using CVParser.Infrastructure.LLM;
using CVParser.Infrastructure.Messaging;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.ConfigureApplicationServices();
builder.Services.ConfigureInfrastructureDatabaseServices(builder.Configuration);
builder.Services.ConfigureInfrastructureLlmServices(builder.Configuration);
builder.Services.ConfigureInfrastructureMessagingServices(builder.Configuration);

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();
