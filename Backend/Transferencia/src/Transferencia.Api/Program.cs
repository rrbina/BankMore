using API.Extensions;
using API.Middlewares;
using Microsoft.AspNetCore.Mvc.Authorization;


var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("https://localhost:7102", "http://localhost:5101");
}

builder.Services.AddControllers(options =>
{
    options.Filters.Add(new AuthorizeFilter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCustomValidation();
builder.Services.AddCustomCors(builder.Environment);
builder.Services.AddFluentValidation();
builder.Services.AddDatabaseConfiguration(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddApplicationServices();
builder.Services.AddAutoMapperConfiguration();
builder.Services.AddMediatRConfiguration();
builder.Services.AddSwaggerDocumentation();
builder.Services.AddRebusConfiguration(builder.Configuration);

var app = builder.Build();
app.UsebankmoreExceptionHandling();
app.UsebankmorePipeline();
app.UseCustomCors();
app.UseAuthorization();
app.MapControllers();

app.Run();

//https://localhost:7102/