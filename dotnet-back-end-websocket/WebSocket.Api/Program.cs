using WebSocket.Api.Common;

var builder = WebApplication.CreateBuilder(args);

builder.AddConfiguration();

builder.AddIntegration();

builder.AddTempoReal();

builder.AddDocumentation();

builder.AddCrossOrigin();

builder.AddEndpointInfrastructure();

//--------------------------------------------------------------//

var app = builder.Build();

app.AddAppSecurity();

if (app.Environment.IsDevelopment())
    app.AddSwaggerDevExtensions();

app.Run();