using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaCursos.Domain;
using System.Collections.Generic;
using System.Text.Json; // <-- Necessário para o JSON

namespace PlataformaCursos.Infrastructure.Persistence.Configurations;

public class CursoConfiguration : IEntityTypeConfiguration<Curso>
{
    public void Configure(EntityTypeBuilder<Curso> builder)
    {
        // Define a tabela
        builder.ToTable("Cursos");

        // Define a chave primária
        builder.HasKey(c => c.Id);

        // Mapeia a propriedade 'Titulo'.
        builder.Property(c => c.Titulo)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Descricao)
            .HasMaxLength(500);

        // Mapeia o preço
        builder.Property(c => c.Preco)
            .HasColumnType("decimal(18,2)");

        // --- Mapeamento Avançado (Backing Fields) ---
        // Mapeia o campo privado '_modulos' para uma coluna JSON
        builder.Property(c => c.Modulos)
            .HasField("_modulos")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!) ?? new List<string>()
            );
    }
}