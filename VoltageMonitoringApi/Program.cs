using System.Text.Json.Serialization;
using VoltageMonitoringApi.Common;
using VoltageMonitoringApi.Features;
using VoltageMonitoringData;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();

builder.Services.AddScoped<IQueryHandler<GetTransformersQuery, PagedResult<TransformerDTO>>, GetTransformersHandler>();
builder.Services.AddScoped<IQueryHandler<GetRegionsQuery, IReadOnlyList<string>>, GetRegionsHandler>();
builder.Services.AddScoped<IQueryHandler<GetReadingsQuery, ReadingsResult>, GetReadingsHandler>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddVoltageMonitoringData(
    builder.Configuration,
    enableSensitiveDataLogging: builder.Environment.IsDevelopment());

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapHealthChecks("/health");

// Configure the HTTP request pipeline.
app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Voltage Monitoring API"));

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
