using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using HotelBooking.Api.Data;
using HotelBooking.Api.Repositories;
using HotelBooking.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Database connection
var conn = builder.Configuration.GetConnectionString("DefaultConnection")
           ?? "Host=localhost;Database=hotel;Username=postgres;Password=postgres";
builder.Services.AddDbContext<HotelDbContext>(options => options.UseNpgsql(conn));

// Repositories & UnitOfWork
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IGuestRepository, GuestRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IGuestService, GuestService>();

// Mock auth via X-User header for demo purposes
builder.Services.AddAuthentication("Bearer").AddJwtBearer("Bearer", options =>
{
    options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            if (ctx.Request.Headers.TryGetValue("X-User", out var v))
                ctx.Token = v;
            return Task.CompletedTask;
        }
    };
    options.RequireHttpsMetadata = false;
});

// **CORS configuration** to allow React dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactDev",
        policy => policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "HotelBooking.Api (RepoPattern)", Version = "v1" });
});

var app = builder.Build();

// Middleware
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

// **Enable CORS before authentication**
app.UseCors("AllowReactDev");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
