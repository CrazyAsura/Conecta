var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Conecta_Server>("conecta-server");

builder.Build().Run();
