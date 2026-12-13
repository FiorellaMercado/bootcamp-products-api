using ProductosApi.Endpoints;
using Scalar.AspNetCore;
using ProductosApi.ExceptionHandling;
using ProductosApi.Application;
using ProductosApi.Infrastructure;
using ProductosApi.Application.Productos;
using Serilog;
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, services, configuration) =>
{   configuration
        .ReadFrom.Configuration(context.Configuration)  
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "ProductosApi")
        .WriteTo.Console();

    // en este caso solo se activa si hay una URL configurada
    var seqUrl = context.Configuration["Seq:ServerUrl"];
    if (!string.IsNullOrWhiteSpace(seqUrl))
        configuration.WriteTo.Seq(seqUrl);
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.Configure<ProductSettings>(                       // <- nuevo
    builder.Configuration.GetSection(ProductSettings.SectionName));
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.Services.InicializarBaseDeDatos();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapProductosEndpoints();


app.Run();
