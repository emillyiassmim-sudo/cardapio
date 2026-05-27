// See https://aka.ms/new-console-template for more information

//Criar

List<string> cardapio = new List<string>();

// add
Console.WriteLine("MENU");

Console.WriteLine();
cardapio.Add("Hambúrguer Especial");
cardapio.Add("Batata Rústica");
cardapio.Add("Refrigerante Artesanal");

Console.WriteLine();
foreach (string c in cardapio)
{
    Console.WriteLine(c);
}

Console.WriteLine();

// inserir e remover
Console.WriteLine("Atualização do MENU");
Console.WriteLine();
cardapio.Insert(0, "Pizza de Quatro queijos");
cardapio.Remove("Refrigerante Artesanal");
foreach (string d in cardapio)
{
    Console.WriteLine(d);
}
Console.WriteLine();
// Buscar e validar

bool existe = cardapio.Contains("Batata Rústica");

int posicao = cardapio.IndexOf("Pizza de Quatro queijos");

Console.WriteLine($"Tem batata rústica no cardápio? {existe}");
Console.WriteLine($"Qual a posição da pizza? {posicao}");
