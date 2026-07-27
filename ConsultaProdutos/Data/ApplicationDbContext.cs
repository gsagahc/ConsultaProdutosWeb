using ConsultaProdutos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
public class ApplicationDbContext : DbContext
{
   


public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            // Força o nome da tabela a ficar em maiúsculo nas aspas
            entity.SetTableName(entity.GetTableName()?.ToUpper());

            // Força o nome de todas as colunas a ficarem em maiúsculo
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(property.GetColumnName()?.ToUpper());
            }
        }
    }
    // Mapeie suas tabelas aqui
    public DbSet<Produtos> tb_produtos { get; set; }
}

