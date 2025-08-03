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
                    AutorId = l.AutorId,
                    EmprestimoId = l.EmprestimoId ?? 0,
                    Disponivel = l.Disponivel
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
                    AutorId = livro.AutorId,
                    EmprestimoId = livro.EmprestimoId ?? 0,
                    Disponivel = livro.Disponivel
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

            app.MapGet("/emprestimos", async (EmprestimoRepository repo) =>
            {
                var emprestimos = await repo.BuscarTodosAsync();
                var emprestimosDto = emprestimos.Select(e => new EmprestimoDTO
                {
                    Id = e.Id,
                    LivroId = e.LivroId,
                    NomeLivro = e.Livro.Titulo,
                    DataRetirada = e.DataRetirada,
                    DataDevolucao = e.DataDevolucao,
                    Entregue = e.Entregue,
                    ValorMulta = e.ValorMulta
                });
                return Results.Ok(emprestimosDto);
            });

            app.MapPost("/emprestimos/{id}", async (int id, EmprestimoRepository repo, LivroRepository LivroRepo) =>
            {
                if (id <= 0) return Results.BadRequest("Id do livro inválido.");
                var livro = await LivroRepo.BuscarPorIdAsync(id);
                if (livro == null) return Results.NotFound("Livro não encontrado.");
                if (!livro.Disponivel) return Results.BadRequest("Livro não disponível.");

                var novoEmprestimo = await repo.NovoEmprestimoAsync(id);
                if (novoEmprestimo == null) return Results.BadRequest("Livro não disponível.");

                var dto = new EmprestimoDTO
                {
                    Id = novoEmprestimo.Id,
                    LivroId = novoEmprestimo.LivroId,
                    NomeLivro = novoEmprestimo.Livro?.Titulo,
                    DataRetirada = novoEmprestimo.DataRetirada,
                    DataDevolucao = novoEmprestimo.DataDevolucao,
                    Entregue = novoEmprestimo.Entregue,
                    ValorMulta = novoEmprestimo.ValorMulta
                };

                return Results.Created($"/emprestimos/{dto.Id}", dto);
            });

            app.MapGet("/emprestimos/{id}", async (int id, EmprestimoRepository repo) =>
            {
                var emprestimo = await repo.BuscarPorIdAsync(id);
                if (emprestimo == null) return Results.NotFound();
                return Results.Ok(emprestimo);
            });

            app.MapGet("/emprestimos/livro/{livroId}", async (int livroId, EmprestimoRepository repo) =>
            {
                var emprestimos = await repo.BuscarAbertosPorLivroAsync(livroId);
                if (emprestimos == null || !emprestimos.Any()) return Results.NotFound();
                return Results.Ok(emprestimos);
            });

            app.MapPut("/emprestimos/{id}", async (int id, Emprestimo emprestimo, EmprestimoRepository repo) =>
            {
                var updatedEmprestimo = await repo.AtualizarAsync(id, emprestimo);
                if (updatedEmprestimo == null) return Results.NotFound();
                return Results.Ok(updatedEmprestimo);
            });

            app.MapPut("/emprestimos/fechar/{id}/{dataDevolucao}", async (int id, string dataDevolucao, EmprestimoRepository repo) =>
            {
                var emprestimo = await repo.BuscarPorIdAsync(id);
                if (emprestimo == null) return Results.NotFound();
                if (emprestimo.Entregue) return Results.BadRequest("Empréstimo já fechado.");
                
                if (!DateTime.TryParse(dataDevolucao, out var data))
                {
                    return Results.BadRequest("Data de devolução inválida.");
                }

                if (data < DateTime.Now)
                {
                    return Results.BadRequest("Data de devolução não pode ser no passado.");
                }

                if (data > emprestimo.DataDevolucao)
                {
                    emprestimo.ValorMulta = (data - emprestimo.DataDevolucao.Value).Days * 1.0m;
                }
                
                var emprestimoFechado = await repo.FecharEmprestimoAsync(id);
                if (emprestimoFechado == null) return Results.NotFound();

                var dto = new EmprestimoDTO
                {
                    Id = emprestimoFechado.Id,
                    LivroId = emprestimoFechado.LivroId,
                    NomeLivro = emprestimoFechado.Livro?.Titulo,
                    DataRetirada = emprestimoFechado.DataRetirada,
                    DataDevolucao = emprestimoFechado.DataDevolucao,
                    Entregue = emprestimoFechado.Entregue,
                    ValorMulta = emprestimoFechado.ValorMulta
                };
                return Results.Ok(dto);
            });




            app.Run();
        }
    }
}