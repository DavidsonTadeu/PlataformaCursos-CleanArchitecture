using System;
using System.Collections.Generic;
using System.Linq;

namespace PlataformaCursos.Domain;

// Esta é a sua "Entidade de Domínio" (ou "Agregado").
public class Curso
{
    // ...
    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = null!; // <-- ADICIONE = null!;
    public string Descricao { get; private set; } = null!; // <-- ADICIONE = null!;
    public decimal Preco { get; private set; }
    public bool Publicado { get; private set; }

    // Lista de módulos do curso. 
    private readonly List<string> _modulos = new List<string>();
    public IReadOnlyList<string> Modulos => _modulos.AsReadOnly();

    // ---- CONSTRUTOR ----
    public Curso(Guid id, string titulo, string descricao, decimal preco)
    {
        // Aqui validamos as "regras de negócio" (invariant)
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("Título não pode ser vazio.");
        if (preco < 0)
            throw new ArgumentException("Preço não pode ser negativo.");

        Id = id;
        Titulo = titulo;
        Descricao = descricao;
        Preco = preco;
        Publicado = false; // Regra de negócio: todo curso começa como rascunho.
    }

    // ---- MÉTODOS DE NEGÓCIO (COMPORTAMENTO) ----

    // Método para alterar o preço, com regras de negócio.
    public void AlterarPreco(decimal novoPreco)
    {
        if (novoPreco < 0)
            throw new InvalidOperationException("Preço não pode ser negativo.");

        // Regra de negócio: Você não pode alterar o preço de um curso já publicado.
        if (Publicado)
            throw new InvalidOperationException("Não é possível alterar o preço de um curso publicado.");

        Preco = novoPreco;
    }

    // Método para adicionar um módulo
    public void AdicionarModulo(string nomeModulo)
    {
        if (string.IsNullOrWhiteSpace(nomeModulo))
            return; // Ou lançar exceção

        _modulos.Add(nomeModulo);
    }

    // Método para publicar o curso
    public string Publicar()
    {
        // Regra de negócio: Um curso só pode ser publicado se tiver ao menos 1 módulo.
        if (!_modulos.Any())
        {
            return "Erro: O curso precisa ter pelo menos um módulo para ser publicado.";
        }

        Publicado = true;
        return "Curso publicado com sucesso!";
    }

    // Construtor privado para o EF Core.
    private Curso() { }
}