using MyAPI.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MyAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<TeacherService>();
builder.Services.AddDbContext<AppDbContext>(options =>
{
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5062, listenOptions =>
    {
        listenOptions.UseHttps("certs/mycert.pfx", "12345");
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		var jwt = builder.Configuration.GetSection("Jwt");
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = jwt["Issuer"],
			ValidAudience = jwt["Audience"],
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"] ?? string.Empty))
		};
	});
builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
	options.AddPolicy("FrontendPolicy", policy =>
	{
		policy
			.WithOrigins(
				"http://localhost:5500",
				"http://127.0.0.1:5500",
				"https://localhost:5500",
				"https://127.0.0.1:5500")
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});
var app = builder.Build();

app.UseHttpsRedirection();

// Error handling should be first to catch all exceptions
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestValidationMiddleware>();
app.UseMiddleware<LoggingMiddleware>();

app.UseRouting();
app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
