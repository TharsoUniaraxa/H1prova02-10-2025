using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using H1prova.Repository;
using H1prova.Services;




var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IProjetoRepository, ProjetoRepository>();
builder.Services.AddSingleton<IVisitaRepository, VisitaRepository>();
builder.Services.AddSingleton<IProjetoService, ProjetoService>();
builder.Services.AddSingleton<IVisitaService, VisitaService>();


var app = builder.Build();



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
