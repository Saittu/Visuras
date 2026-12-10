using Microsoft.EntityFrameworkCore;
using Visura.Application.Interfaces;
using Visura.Application.Interfaces.Services;
using Visura.Application.UseCases.usuarios.ListarUsuarios;
using Visura.Application.UseCases.usuarios.Usuarios;
using Visura.infrastructure.Persistence.Context;
using Visura.infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();

#region Usuario

builder.Services.AddScoped<ConsultarUsuariosUseCase>();
builder.Services.AddScoped<CriarUsuarioUseCase>();
builder.Services.AddScoped<AtualizarUsuarioUseCase>();
builder.Services.AddScoped<DeleteUseCase>();

#endregion


builder.Services.AddDbContext<VisuraDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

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