using LayerFlow.Domain.Entities;
using LayerFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LayerFlow.Infrastructure.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nome).IsRequired().HasMaxLength(150);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(150);
        builder.HasIndex(c => c.Email).IsUnique();

        builder.Property(c => c.Telefone).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Cep).IsRequired().HasMaxLength(10);
        builder.Property(c => c.Logradouro).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Numero).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Complemento).HasMaxLength(100);
        builder.Property(c => c.Bairro).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Cidade).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Uf).IsRequired().HasMaxLength(2);
    }
}

public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materiais");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Sku).IsRequired().HasMaxLength(50);
        builder.HasIndex(m => m.Sku).IsUnique();

        builder.Property(m => m.Nome).IsRequired().HasMaxLength(120);
        builder.Property(m => m.Cor).IsRequired().HasMaxLength(50);
        builder.Property(m => m.Marca).IsRequired().HasMaxLength(80);
        builder.Property(m => m.CustoPorKg).HasColumnType("decimal(10,2)");
        builder.Property(m => m.EstoqueGramas).HasColumnType("decimal(10,2)");
        builder.Property(m => m.EstoqueMinimoGramas).HasColumnType("decimal(10,2)");

        builder.HasData(
            new
            {
                Id = 1,
                Sku = "PLA-PRETO-175",
                Nome = "PLA Preto 1.75mm",
                Tipo = TipoMaterial.PLA,
                Cor = "Preto",
                Marca = "3DLab",
                CustoPorKg = 120.00m,
                EstoqueGramas = 3000.00m,
                EstoqueMinimoGramas = 500.00m,
                Ativo = true
            },
            new
            {
                Id = 2,
                Sku = "PETG-BRANCO-175",
                Nome = "PETG Branco 1.75mm",
                Tipo = TipoMaterial.PETG,
                Cor = "Branco",
                Marca = "3DLab",
                CustoPorKg = 140.00m,
                EstoqueGramas = 2000.00m,
                EstoqueMinimoGramas = 500.00m,
                Ativo = true
            },
            new
            {
                Id = 3,
                Sku = "ABS-CINZA-175",
                Nome = "ABS Cinza 1.75mm",
                Tipo = TipoMaterial.ABS,
                Cor = "Cinza",
                Marca = "Voolt3D",
                CustoPorKg = 130.00m,
                EstoqueGramas = 1500.00m,
                EstoqueMinimoGramas = 400.00m,
                Ativo = true
            },
            new
            {
                Id = 4,
                Sku = "RESINA-CINZA-500",
                Nome = "Resina Standard Cinza",
                Tipo = TipoMaterial.Resina,
                Cor = "Cinza",
                Marca = "Anycubic",
                CustoPorKg = 180.00m,
                EstoqueGramas = 1000.00m,
                EstoqueMinimoGramas = 300.00m,
                Ativo = true
            }
        );
    }
}

public class MovimentacaoEstoqueConfiguration : IEntityTypeConfiguration<MovimentacaoEstoque>
{
    public void Configure(EntityTypeBuilder<MovimentacaoEstoque> builder)
    {
        builder.ToTable("MovimentacoesEstoque");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.QuantidadeGramas).HasColumnType("decimal(10,2)");
        builder.Property(m => m.SaldoApos).HasColumnType("decimal(10,2)");
        builder.Property(m => m.Motivo).HasMaxLength(250);
        builder.Property(m => m.DocumentoReferencia).HasMaxLength(100);

        builder.HasOne(m => m.Material)
            .WithMany(mat => mat.Movimentacoes)
            .HasForeignKey(m => m.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ImpressoraConfiguration : IEntityTypeConfiguration<Impressora>
{
    public void Configure(EntityTypeBuilder<Impressora> builder)
    {
        builder.ToTable("Impressoras");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Nome).IsRequired().HasMaxLength(100);
        builder.Property(i => i.Modelo).IsRequired().HasMaxLength(100);

        builder.HasData(
            new Impressora
            {
                Id = 1,
                Nome = "FDM-01",
                Modelo = "Bambu Lab A1",
                Tecnologia = Tecnologia.FDM,
                Status = StatusImpressora.Disponivel,
                Ativa = true
            },
            new Impressora
            {
                Id = 2,
                Nome = "FDM-02",
                Modelo = "Creality Ender 3 V3",
                Tecnologia = Tecnologia.FDM,
                Status = StatusImpressora.Disponivel,
                Ativa = true
            },
            new Impressora
            {
                Id = 3,
                Nome = "SLA-01",
                Modelo = "Elegoo Mars 4",
                Tecnologia = Tecnologia.SLA,
                Status = StatusImpressora.Disponivel,
                Ativa = true
            }
        );
    }
}

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Codigo).IsRequired().HasMaxLength(30);
        builder.HasIndex(p => p.Codigo).IsUnique();

        builder.Property(p => p.CodigoExterno).HasMaxLength(80);
        builder.HasIndex(p => p.CodigoExterno)
            .IsUnique()
            .HasFilter("[CodigoExterno] IS NOT NULL");

        builder.Property(p => p.Observacoes).HasMaxLength(500);
        builder.Property(p => p.MotivoCancelamento).HasMaxLength(300);

        builder.HasOne(p => p.Cliente)
            .WithMany(c => c.Pedidos)
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
{
    public void Configure(EntityTypeBuilder<ItemPedido> builder)
    {
        builder.ToTable("ItensPedido");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.NomePeca).IsRequired().HasMaxLength(150);
        builder.Property(i => i.ArquivoModelo).HasMaxLength(200);
        builder.Property(i => i.PesoGramas).HasColumnType("decimal(10,2)");
        builder.Property(i => i.CustoUnitario).HasColumnType("decimal(10,2)");
        builder.Property(i => i.PrecoUnitario).HasColumnType("decimal(10,2)");

        builder.HasOne(i => i.Pedido)
            .WithMany(p => p.Itens)
            .HasForeignKey(i => i.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Material)
            .WithMany(m => m.ItensPedido)
            .HasForeignKey(i => i.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OrcamentoConfiguration : IEntityTypeConfiguration<Orcamento>
{
    public void Configure(EntityTypeBuilder<Orcamento> builder)
    {
        builder.ToTable("Orcamentos");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CustoMaterial).HasColumnType("decimal(10,2)");
        builder.Property(o => o.CustoEnergia).HasColumnType("decimal(10,2)");
        builder.Property(o => o.CustoMaquina).HasColumnType("decimal(10,2)");
        builder.Property(o => o.CustoMaoDeObra).HasColumnType("decimal(10,2)");
        builder.Property(o => o.CustoTotal).HasColumnType("decimal(10,2)");
        builder.Property(o => o.ValorPecas).HasColumnType("decimal(10,2)");
        builder.Property(o => o.ValorFrete).HasColumnType("decimal(10,2)");
        builder.Property(o => o.ValorTotal).HasColumnType("decimal(10,2)");
        builder.Property(o => o.MotivoRecusa).HasMaxLength(300);

        builder.HasOne(o => o.Pedido)
            .WithOne(p => p.Orcamento)
            .HasForeignKey<Orcamento>(o => o.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class OrdemProducaoConfiguration : IEntityTypeConfiguration<OrdemProducao>
{
    public void Configure(EntityTypeBuilder<OrdemProducao> builder)
    {
        builder.ToTable("OrdensProducao");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.GramasConsumidas).HasColumnType("decimal(10,2)");

        builder.HasOne(o => o.ItemPedido)
            .WithOne(i => i.OrdemProducao)
            .HasForeignKey<OrdemProducao>(o => o.ItemPedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.Impressora)
            .WithMany(i => i.OrdensProducao)
            .HasForeignKey(o => o.ImpressoraId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class EntregaConfiguration : IEntityTypeConfiguration<Entrega>
{
    public void Configure(EntityTypeBuilder<Entrega> builder)
    {
        builder.ToTable("Entregas");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Cep).HasMaxLength(10);
        builder.Property(e => e.EnderecoCompleto).HasMaxLength(300);
        builder.Property(e => e.CodigoRastreio).HasMaxLength(80);
        builder.Property(e => e.ValorFrete).HasColumnType("decimal(10,2)");
        builder.Property(e => e.RecebidoPor).HasMaxLength(120);

        builder.HasOne(e => e.Pedido)
            .WithOne(p => p.Entrega)
            .HasForeignKey<Entrega>(e => e.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class HistoricoStatusPedidoConfiguration : IEntityTypeConfiguration<HistoricoStatusPedido>
{
    public void Configure(EntityTypeBuilder<HistoricoStatusPedido> builder)
    {
        builder.ToTable("HistoricosStatusPedido");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Usuario).IsRequired().HasMaxLength(120);
        builder.Property(h => h.Observacao).HasMaxLength(300);

        builder.HasOne(h => h.Pedido)
            .WithMany(p => p.Historicos)
            .HasForeignKey(h => h.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome).IsRequired().HasMaxLength(120);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(150);
        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.SenhaHash).IsRequired().HasMaxLength(250);
        builder.Property(u => u.Perfil).IsRequired().HasMaxLength(30);

        builder.HasData(
            new Usuario
            {
                Id = 1,
                Nome = "Administrador LayerFlow",
                Email = "admin@layerflow.com",
                // Hash SHA-256 placeholder para seed inicial (substituir na etapa de JWT/Auth)
                SenhaHash = "ADMIN_SEED_HASH_TEMP",
                Perfil = "Admin"
            }
        );
    }
}
