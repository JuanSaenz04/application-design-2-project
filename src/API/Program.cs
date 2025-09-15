using DataAccess;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;
using Services;
using Services.Interfaces;
using Services.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DataAccess
builder.Services.AddDbContext<SqlContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IRepository<User>, UserRepository>();
builder.Services.AddScoped<IRepository<Event>, EventRepository>();
builder.Services.AddScoped<IRepository<Role>, RoleRepository>();
builder.Services.AddScoped<IRepository<Domain.Attraction>, AttractionRepository>();
builder.Services.AddScoped<IRepository<Domain.Incident>, IncidentRepository>();

// Services
builder.Services.AddAutoMapper(cfg => { }, typeof(UserProfile).Assembly);
builder.Services.AddSingleton<ITimeService, TimeService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IEventService, EventService>();

builder.Services.AddScoped<IAttractionService, AttractionService>();

builder.Services.AddScoped<IIncidentService, IncidentService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
