using System;
using System.Collections.Generic;

var raiz = new No { Nome = "Projetos" };
var app = new No { Nome = "AppWeb" };
var programa = new No { Nome = "Program.cs" };
var leiaMe = new No { Nome = "README.md" };

raiz.Filhos.Add(app);
raiz.Filhos.Add(leiaMe);
app.Filhos.Add(programa);

Console.WriteLine($"Raiz: {raiz.Nome}");
Console.WriteLine($"Filhos da raiz: {raiz.Filhos.Count}");
Console.WriteLine($"AppWeb é folha? {app.Filhos.Count == 0}");
Console.WriteLine($"Program.cs é folha? {programa.Filhos.Count == 0}");

if (args.Contains("--verificar"))
{
    if (raiz.Filhos.Count != 2 || app.Filhos.Single() != programa || programa.Filhos.Count != 0)
        throw new InvalidOperationException("Estrutura da árvore");
    if (new No().Filhos.Count != 0) throw new InvalidOperationException("Nó folha");
    Console.WriteLine("VERIFICAÇÃO OK");
}

// Modelo didático: quem monta a estrutura deve impedir ciclos
// e garantir que cada nó não raiz tenha um único pai.
class No
{
    public string Nome { get; set; } = "";
    public List<No> Filhos { get; } = new();
}
