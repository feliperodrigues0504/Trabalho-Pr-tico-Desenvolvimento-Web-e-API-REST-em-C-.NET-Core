using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OficinaMecanica.Domain.Entities;

namespace OficinaMecanica.Infrastructure.Data.Configurations;

public class OrdemServicoConfiguration : IEntityTypeConfiguration<OrdemServico>
{
    public void Configure(EntityTypeBuilder<OrdemServico> builder)
    {
        builder.ToTable("ordens_servico");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id).HasColumnName("id");

        builder.Property(o => o.Descricao)
            .HasColumnName("descricao")
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(o => o.DataEntrada)
            .HasColumnName("data_entrada")
            .IsRequired();

        builder.Property(o => o.Valor)
            .HasColumnName("valor")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(o => o.VeiculoId)
            .HasColumnName("veiculo_id");

        // Relacionamento 1:N — Veiculo (1) -> OrdemServico (N)
        builder.HasOne(o => o.Veiculo)
            .WithMany(v => v.OrdensServico)
            .HasForeignKey(o => o.VeiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Dados iniciais (seed) para facilitar os testes
        builder.HasData(
            new
            {
                Id = Guid.Parse("b1b2c3d4-0001-4000-8000-000000000001"),
                Descricao = "Troca de óleo e filtro de óleo",
                DataEntrada = new DateOnly(2026, 12, 1),
                Valor = 180.00m,
                VeiculoId = VeiculoConfiguration.VeiculoUnoId
            },
            new
            {
                Id = Guid.Parse("b1b2c3d4-0002-4000-8000-000000000002"),
                Descricao = "Alinhamento e balanceamento",
                DataEntrada = new DateOnly(2026, 12, 3),
                Valor = 150.00m,
                VeiculoId = VeiculoConfiguration.VeiculoUnoId
            },
            new
            {
                Id = Guid.Parse("b1b2c3d4-0003-4000-8000-000000000003"),
                Descricao = "Revisão do sistema de freios (pastilhas e discos)",
                DataEntrada = new DateOnly(2026, 12, 5),
                Valor = 420.00m,
                VeiculoId = VeiculoConfiguration.VeiculoGolId
            }
        );
    }
}
