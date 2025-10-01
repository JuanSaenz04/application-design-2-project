using API.Filters;
using ServiceFactory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ExceptionFilter>();
    options.Filters.Add<JwtAuthenticationFilter>();
});

builder.Services.AddServices(builder.Configuration, typeof(Program).Assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(ServiceFactoryHandler.AllowSpecificOrigins);

// app.UseHttpsRedirection();

app.MapControllers();

app.Run();
