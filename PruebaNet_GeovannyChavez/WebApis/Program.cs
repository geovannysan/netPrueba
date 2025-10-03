using Infraestructura.Repository;
using Aplicacion.UseCase;
using WebApis.Module;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddInfraestructura();
builder.Services.addAplicationService();
builder.Services.AddJWTSecuritys(builder.Configuration);
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddCors(op =>
//{
//    op.AddPolicy("cors", policy =>
//    {
//        policy.AllowAnyOrigin();
//        policy.AllowAnyHeader();
//        policy.AllowAnyMethod();
//    });
//});
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()      // Permite cualquier origen
              .AllowAnyHeader()      // Permite cualquier header
              .AllowAnyMethod();     // Permite cualquier método (GET, POST, PUT, DELETE)
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors();
app.UseHttpsRedirection();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;