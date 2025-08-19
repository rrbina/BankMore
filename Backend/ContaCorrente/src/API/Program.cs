using API.Extensions;
using DeveloperStore.Sales.Consumer.API.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;


var builder = WebApplication.CreateBuilder(args);
if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("https://localhost:7101", "http://localhost:5100");
}

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddControllers(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.Filters.Add(new AuthorizeFilter(policy));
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
app.UsebankmorePipeline();
app.UseCustomCors();
app.UseAuthorization();
app.MapControllers();

app.UseAuthentication();
app.UseAuthorization();


app.Run();

//https://localhost:7101/
