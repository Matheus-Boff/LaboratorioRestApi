using Microsoft.EntityFrameworkCore;
using LaboratorioRestApi;
using LaboratorioRestApi.Repositories;

namespace LaboratorioRestApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<LaboratorioContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<AutorRepository>();
            builder.Services.AddScoped<LivroRepository>();
            builder.Services.AddScoped<EmprestimoRepository>();

            builder.Services.AddControllers().AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
                });

            var app = builder.Build();

            app.UseHttpsRedirection();

            app.MapGet("/autores/ultimonome", async (AutorRepository repo, string ultimoNome) =>
                await repo.BuscarPorUltimoNomeAsync(ultimoNome));

            app.MapPost("/autores", async (Autor autor, AutorRepository repo) =>
                await repo.AdicionarAsync(autor));

            app.MapPut("/autores/{id}", async (int id, Autor autor, AutorRepository repo) =>
                await repo.AtualizarAsync(id, autor));

            app.MapGet("/livros", async (LivroRepository repo) =>
            {
                var livros = await repo.BuscarTodosAsync();
                return livros.Select(l => new LivroDTO
                {
                    Id = l.Id,
                    Titulo = l.Titulo,
                    NomeAutor = l.Autor.PrimeiroNome + " " + l.Autor.UltimoNome,
                    AutorId = l.AutorId
                });
            });

            app.MapGet("/livros/autor/{autorId}", async (int autorId, LivroRepository repo) =>
            {
                var livros = await repo.BuscarPorAutorAsync(autorId);
                if (livros == null || !livros.Any()) return Results.NotFound();
                return Results.Ok(livros.Select(livro => new LivroDTO
                {
                    Id = livro.Id,
                    Titulo = livro.Titulo,
                    NomeAutor = livro.Autor.PrimeiroNome + " " + livro.Autor.UltimoNome,
                    AutorId = livro.AutorId
                }));
            });

            app.MapPost("/livros", async (Livro livro, LivroRepository livroRepo, AutorRepository autorRepo) =>
            {
                if (livro.AutorId <= 0) return Results.BadRequest("AutorId inválido.");
                var autor = await autorRepo.BuscarPorIdAsync(livro.AutorId);
                if (autor == null) return Results.BadRequest("Autor não encontrado.");

                livro.Autor = autor;

                var novoLivro = await livroRepo.AdicionarAsync(livro);

                return Results.Created($"/livros/{novoLivro.Id}", new LivroDTO
                {
                    Id = novoLivro.Id,
                    Titulo = novoLivro.Titulo,
                    NomeAutor = novoLivro.Autor.PrimeiroNome + " " + novoLivro.Autor.UltimoNome,
                    AutorId = novoLivro.AutorId
                });
            });




            app.Run();
        }
    }
}