using TestCSharp.Data;
using TestCSharp.Models;

using var context = new AppDbContext();

// 1. Inserir um registro
var novoProduto = new Produto
{
    Nome = "Notebook Dell",
    Preco = 4500.00m
};

context.Produtos.Add(novoProduto);
await context.SaveChangesAsync();
Console.WriteLine($"Produto salvo com ID: {novoProduto.Id}");

// 2. Listar os registros do Oracle
var lista = context.Produtos.ToList();
foreach (var item in lista)
{
    Console.WriteLine($"ID: {item.Id} | Nome: {item.Nome} | Preço: R$ {item.Preco}");
}