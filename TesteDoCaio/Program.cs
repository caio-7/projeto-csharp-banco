using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Rota 1: Página inicial
app.MapGet("/", () => "Bem-vindo à API do Caio! 🚀 Acesse /produtos para ver o banco.");

// Rota 2: Consulta o Banco e devolve JSON
app.MapGet("/produtos", () =>
{
    var lista = new List<object>();
    var stringConexao = "Host=db;Username=admin;Password=adminpassword;Database=meubanco";

    using (var conexao = new NpgsqlConnection(stringConexao))
    {
        conexao.Open();
        using (var cmd = new NpgsqlCommand("SELECT * FROM Produtos", conexao))
        using (var leitor = cmd.ExecuteReader())
        {
            while (leitor.Read())
            {
                // Adiciona cada produto numa lista
                lista.Add(new { 
                    Id = leitor["Id"], 
                    Nome = leitor["Nome"], 
                    Preco = leitor["Preco"] 
                });
            }
        }
    }
    return lista; // O C# transforma isso em JSON automaticamente!
});

// Rota 3: Adicionar produto via URL (Só para teste rápido!)
// Exemplo de uso: /adicionar?nome=CocaCola&preco=10
app.MapGet("/adicionar", (string nome, decimal preco) => 
{
    var stringConexao = "Host=db;Username=admin;Password=adminpassword;Database=meubanco";
    using (var conexao = new NpgsqlConnection(stringConexao))
    {
        conexao.Open();
        using (var cmd = new NpgsqlCommand("INSERT INTO Produtos (Nome, Preco) VALUES (@n, @p)", conexao))
        {
            cmd.Parameters.AddWithValue("n", nome);
            cmd.Parameters.AddWithValue("p", preco);
            cmd.ExecuteNonQuery();
        }
    }
    return $"Produto '{nome}' adicionado com sucesso!";
});

app.Run();