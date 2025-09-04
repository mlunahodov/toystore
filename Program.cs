// Program.cs
using Microsoft.EntityFrameworkCore;
using ToyStore.Data;
using ToyStore.Models;

var builder = WebApplication.CreateBuilder(args);

// 1) Registrar o DbContext (sem variável de ambiente; pega do appsettings.json)
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseOracle(conn));

// (opcional) Swagger pra testar
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger no Dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2) Migrar e semear dados (para evitar ORA-00904)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    var count = await db.Brinquedos.CountAsync(); // evita True/False no SQL
    if (count == 0)
    {
        db.Brinquedos.AddRange(
            new Brinquedo
            {
                Nome_brinquedo = "Carrinho Turbo",
                Tipo_brinquedo = "Veículo",
                Classificacao = "3+",
                Tamanho = "Médio",
                Preco = 79.90m
            },
            new Brinquedo
            {
                Nome_brinquedo = "Boneca Fashion",
                Tipo_brinquedo = "Boneca",
                Classificacao = "4+",
                Tamanho = "Pequeno",
                Preco = 99.50m
            }
        );
        await db.SaveChangesAsync();
        Console.WriteLine("[DB] Seed inserido: 2 brinquedos de exemplo.");
    }
}

// 3) Endpoints CRUD completos

// LISTAR todos
app.MapGet("/brinquedos", async (AppDbContext db) =>
    Results.Ok(await db.Brinquedos.AsNoTracking().ToListAsync()));

// OBTER por id
app.MapGet("/brinquedos/{id:int}", async (int id, AppDbContext db) =>
{
    var b = await db.Brinquedos.AsNoTracking().SingleOrDefaultAsync(x => x.Id_brinquedo == id);
    return b is null ? Results.NotFound() : Results.Ok(b);
});

// CRIAR
app.MapPost("/brinquedos", async (Brinquedo b, AppDbContext db) =>
{
    db.Brinquedos.Add(b);
    await db.SaveChangesAsync();
    return Results.Created($"/brinquedos/{b.Id_brinquedo}", b);
});

// ATUALIZAR (PUT – todos os campos)
app.MapPut("/brinquedos/{id:int}", async (int id, Brinquedo input, AppDbContext db) =>
{
    var b = await db.Brinquedos.FindAsync(id);
    if (b is null) return Results.NotFound();

    b.Nome_brinquedo = input.Nome_brinquedo;
    b.Tipo_brinquedo = input.Tipo_brinquedo;
    b.Classificacao = input.Classificacao;
    b.Tamanho = input.Tamanho;
    b.Preco = input.Preco;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// REMOVER
app.MapDelete("/brinquedos/{id:int}", async (int id, AppDbContext db) =>
{
    var b = await db.Brinquedos.FindAsync(id);
    if (b is null) return Results.NotFound();

    db.Brinquedos.Remove(b);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
