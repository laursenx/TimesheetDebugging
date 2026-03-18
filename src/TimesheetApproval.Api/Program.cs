using TimesheetApproval.Application.Interfaces;
using TimesheetApproval.Application.Services;
using TimesheetApproval.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IEmployeeRepository, InMemoryEmployeeRepository>();
builder.Services.AddSingleton<IProjectRepository, InMemoryProjectRepository>();
builder.Services.AddSingleton<ITimeEntryRepository, InMemoryTimeEntryRepository>();

builder.Services.AddScoped<TimeEntryService>();
builder.Services.AddScoped<ApprovalService>();
builder.Services.AddScoped<ReportingService>();
builder.Services.AddScoped<WeekCalculator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
