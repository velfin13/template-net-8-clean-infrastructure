using Me.VelfinVelasquez.Api;
using Me.VelfinVelasquez.Application;
using Me.VelfinVelasquez.Common;
using Me.VelfinVelasquez.External;
using Me.VelfinVelasquez.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
        .AddWebApi()
        .AddCommon()
        .AddApplication()
        .AddExternal(builder.Configuration)
        .AddPersistence(builder.Configuration);

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
