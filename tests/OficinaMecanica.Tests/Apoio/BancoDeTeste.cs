using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OficinaMecanica.Infrastructure.Data;

namespace OficinaMecanica.Tests.Apoio;

/// <summary>
/// Banco SQLite em memória, criado do zero para cada teste.
/// Usa o mesmo AppDbContext e os mesmos mapeamentos Fluent API do sistema, inclusive os
/// dados iniciais (3 veículos e 3 ordens de serviço), e respeita o índice único da placa e a FK.
/// Não precisa de PostgreSQL instalado: roda em qualquer máquina e no CI.
/// </summary>
public sealed class BancoDeTeste : IDisposable
{
    private readonly SqliteConnection _conexao;
    private readonly DbContextOptions<AppDbContext> _opcoes;

    public BancoDeTeste()
    {
        // O banco ":memory:" existe enquanto a conexão estiver aberta
        _conexao = new SqliteConnection("DataSource=:memory:");
        _conexao.Open();

        _opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_conexao)
            .Options;

        using var contexto = NovoContexto();
        contexto.Database.EnsureCreated();
    }

    /// <summary>
    /// Contexto novo sobre o mesmo banco. Use um contexto separado para conferir o que foi
    /// gravado: assim a leitura vem do banco, e não do cache do contexto usado pelo serviço.
    /// </summary>
    public AppDbContext NovoContexto() => new(_opcoes);

    public void Dispose() => _conexao.Dispose();
}
