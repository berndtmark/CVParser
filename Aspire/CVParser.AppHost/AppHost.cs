var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume("cvparser-data")
    .WithPgWeb();

var db = postgres.AddDatabase("cvparser-db");

var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithManagementPlugin();

builder.AddDotnetProject("cvparser", "../../CVParser/CVParser.csproj")
    .WithReference(db)
    .WithReference(rabbitmq)
    .WaitFor(postgres)
    .WaitFor(db)
    .WaitFor(rabbitmq);

builder.Build().Run();
