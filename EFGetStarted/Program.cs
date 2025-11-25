using System;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

using var db = new BloggingContext();

// Note: This sample requires the database to be created before running.
Console.WriteLine($"Database path: {db.DbPath}.");



var blog = await db.Blogs.OrderBy(b => b.BlogId).FirstOrDefaultAsync();

Console.WriteLine("Menu de operações: \n1- Adicionar Blog \n2- Listar Blogs e Posts \n3- Atualizar Blog \n4- Deletar Blog");
string? caso = Console.ReadLine();
switch(caso)
{
case "1":
Console.WriteLine("Adicionando um Blog \nNome do blog:");
string? Url = Console.ReadLine();
db.Add(new Blog { Url = Url });

await db.SaveChangesAsync();
break;

case "2":
// Read

db.Blogs.ToList().ForEach(b => Console.WriteLine($"BlogId: {b.BlogId} - Url: {b.Url}"));
Console.WriteLine($"Total de blogs: { await db.Blogs.CountAsync() }");
if(blog == null)
{
    Console.WriteLine("Nenhum blog encotnrado");
    return;
}
Console.WriteLine("Id do blog que deseja ver o conteudo:");
string escolhaPost = Console.ReadLine();
int num = int.Parse(escolhaPost);
var teste = db.Blogs.Where(b => b.BlogId == num)
.Include(b => b.Posts);

Console.WriteLine($"Blog \t ID: {teste.First().BlogId} - Url: {teste.First().Url}");
foreach(var post in teste.First().Posts)
{
    Console.WriteLine($"\t Id do post: {post.PostId} - Titulo: {post.Title} - Conteudo: {post.Content}");
}


break;

case "3":
// Update
Console.WriteLine("Qual blog deseja atualizar?");


blog.Posts.Add(
new Post { Title = varTitle, Content = varContent });
await db.SaveChangesAsync();
break;

case "4":
// Delete
Console.WriteLine("Qual voce deseja deletar?");
Console.WriteLine("Delete the blog");
db.Remove(blog.BlogId);
await db.SaveChangesAsync();
break;

default:
Console.WriteLine("Opção inválida");
break;
}


// contando quantidade de blogs