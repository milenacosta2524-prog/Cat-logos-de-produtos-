using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1. Criar e inicializar a lista
        List<string> catalogo = new List<string>();

        catalogo.Add("Hambúrguer Especial");
        catalogo.Add("Batata Rústica");
        catalogo.Add("Refrigerante Artesanal");

        // 2. Mostrar na tela usando foreach
        Console.WriteLine("CATÁLOGO INICIAL:");

        foreach (string produto in catalogo)
        {
            Console.WriteLine(produto);
        }

        // 3. Inserir no início da lista
        catalogo.Insert(0, "Pizza Quatro Queijos");

        // Remover item pelo nome
        catalogo.Remove("Refrigerante Artesanal");

        // 4. Buscar e validar

        // Verificar se existe
        bool existeBatata = catalogo.Contains("Batata Rústica");

        Console.WriteLine("\nBatata Rústica está na lista?");
        Console.WriteLine(existeBatata);

        // Mostrar índice da pizza
        int indicePizza = catalogo.IndexOf("Pizza Quatro Queijos");

        Console.WriteLine("\nÍndice da Pizza Quatro Queijos:");
        Console.WriteLine(indicePizza);

        // 5. Mostrar lista final usando for
        Console.WriteLine("\nCATÁLOGO FINAL:");

        for (int i = 0; i < catalogo.Count; i++)
        {
            Console.WriteLine(i + " - " + catalogo[i]);
        }

        // Mostrar total de itens
        Console.WriteLine("\nTotal de itens:");
        Console.WriteLine(catalogo.Count);
    }
}