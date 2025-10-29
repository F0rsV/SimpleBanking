using Microsoft.EntityFrameworkCore;
using SimpleBanking.Core.Abstractions;
using SimpleBanking.Core.Services.Interfaces;
using SimpleBanking.Core.Services;
using SimpleBanking.Infrastructure;
using SimpleBanking.Infrastructure.Repositories;
using SimpleBanking.Core.Errors;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION") 
    ?? builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("No DB connection string configured.");

builder.Services.AddDbContext<BankingDbContext>(opt =>
    opt.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(5, TimeSpan.FromSeconds(2), null)));

builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BankingDbContext>();
    db.Database.Migrate();
}

// TODO: Maybe change approach from exeption-driven to some other
app.UseExceptionHandler(appBuilder =>
{
    appBuilder.Run(async context =>
    {
        var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>()?.Error;
        var (code, message) = exception switch
        {
            EntityNotFoundException e => (StatusCodes.Status404NotFound, e.Message),
            DomainValidationException e => (StatusCodes.Status400BadRequest, e.Message),
            DomainConflictException e => (StatusCodes.Status409Conflict, e.Message),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error")
        };
        context.Response.StatusCode = code;
        await context.Response.WriteAsJsonAsync(new { error = message });
    });
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
//app.UseAuthorization();

app.MapControllers();
app.Run();
