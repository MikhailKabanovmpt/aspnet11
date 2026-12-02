using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Data;
using OnlineStoreApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithJwt();

builder.Services.AddDbContext<OnlineStoreApiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddApplicationServices();

// Безопасность
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAppAuthorization();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddLoginRateLimiting(builder.Configuration);

var app = builder.Build();

await DbInitializer.InitializeAsync(app.Services, app.Configuration);

app.UseSwagger();
app.UseSwaggerUI();

// Порядок важен:
//  - CORS до rate limiter и авторизации, чтобы и ответы 401/403/429 получали CORS-заголовки
//    (иначе браузер скроет статус и покажет просто «CORS error»);
//  - аутентификация раньше авторизации.
// UseHttpsRedirection намеренно нет: редирект ломает CORS preflight с http-фронтенда.
app.UseRouting();
app.UseCors(CorsPolicies.Frontend);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
