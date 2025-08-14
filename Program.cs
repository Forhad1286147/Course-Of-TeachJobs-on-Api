using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic.FileIO;
using TechJobs.Infrastructure.Data;
using TechJobs.Infrastructure.Repositories.GenericRepository.Implementation;
using TechJobs.Infrastructure.Repositories.GenericRepository.Interfaces;
using TechJobs.Infrastructure.Repositories.SPGenericRepository.Implementation;
using TechJobs.Infrastructure.Repositories.SPGenericRepository.Interfaces;
using TechJobs.Infrastructure.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<TechJobsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TechJobsCS")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IGenericStoredProcedureRepository, GenericStoredProcedureRepository>();





builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configure JSON options to handle circular references in entity relationships
builder.Services.AddControllers().AddJsonOptions(x =>
 x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();