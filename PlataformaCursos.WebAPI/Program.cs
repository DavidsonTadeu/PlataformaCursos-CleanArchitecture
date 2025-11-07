using Microsoft.EntityFrameworkCore;
using PlataformaCursos.Application.Features.Cursos.Commands;
using PlataformaCursos.Application.Interfaces;
using PlataformaCursos.Infrastructure.Persistence;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// --- SEÇÃO DE SERVIÇOS ---

// 1. Pega a string de conexão
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Adiciona o AppDbContext (Implementação)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(connectionString,
        // Diz ao EF Core onde as Migrations estão
        b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
    );
});

// 3. Conecta a Interface (IAppDbContext) com a Implementação (AppDbContext)
builder.Services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

// 4. Registra o MediatR (Handlers do CQRS)
builder.Services.AddMediatR(typeof(CreateCursoCommand).Assembly);

// Serviços padrão da API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- FIM DA SEÇÃO DE SERVIÇOS ---

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Mapeia os Controllers (que vamos criar)
app.MapControllers();

app.Run();