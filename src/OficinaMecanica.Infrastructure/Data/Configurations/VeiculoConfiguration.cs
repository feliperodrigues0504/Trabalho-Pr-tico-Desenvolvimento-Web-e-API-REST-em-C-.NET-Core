using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Infrastructure.Data.Configurations;

public class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo>
{
    // IDs fixos dos dados iniciais (usados nos exemplos do README e do .http)
    public static readonly Guid VeiculoUnoId = Guid.Parse("a1b2c3d4-0001-4000-8000-000000000001");
    public static readonly Guid VeiculoGolId = Guid.Parse("a1b2c3d4-0002-4000-8000-000000000002");
    public static readonly Guid VeiculoOnixId = Guid.Parse("a1b2c3d4-0003-4000-8000-000000000003");

    public void Configure(EntityTypeBuilder<Veiculo> builder)
    {
        builder.ToTable("veiculos");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Id).HasColumnName("id");

        builder.Property(v => v.Placa)
            .HasColumnName("placa")
            .IsRequired()
            .HasMaxLength(7);

        builder.HasIndex(v => v.Placa).IsUnique();

        builder.Property(v => v.Modelo)
            .HasColumnName("modelo")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.Ano)
            .HasColumnName("ano")
            .IsRequired();

        builder.Property(v => v.Proprietario)
            .HasColumnName("proprietario")
            .IsRequired()
            .HasMaxLength(150);

        // Dados iniciais (seed) para facilitar os testes
        builder.HasData(
            new { Id = VeiculoUnoId, Placa = "ABC1D23", Modelo = "Fiat Uno", Ano = 2015, Proprietario = "Carlos Henrique Silva" },
            new { Id = VeiculoGolId, Placa = "BRA2E19", Modelo = "Volkswagen Gol", Ano = 2019, Proprietario = "Mariana Souza Lima" },
            new { Id = VeiculoOnixId, Placa = "QWE4567", Modelo = "Chevrolet Onix", Ano = 2022, Proprietario = "João Pedro Alves" }
        );
    }
}
