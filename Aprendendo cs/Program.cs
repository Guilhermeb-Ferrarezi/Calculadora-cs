using System;
using System.Collections.Generic;
using System.Threading.Tasks;

static class Aprendendo_cs
{
    
    static List<int> nums()
    {
        var numeros = new List<int>();
        Console.Write("Digite a quantidade de números: ");
        string nums1 = Console.ReadLine();


        if (!int.TryParse(nums1, out int num1))
        {
            Console.WriteLine("Erro: Digite um número válido");
            return new List<int>();
        }


        int qtd = num1;

        switch (qtd)
        {
            case < 2:
                Console.WriteLine("Digite um número maior que 2");
                return new List<int>();
            case >= 20:
                Console.WriteLine("Número muito grande pae");
                return new List<int>();
            default:
                Console.WriteLine();
                break;
        }
        
        for (int i = 0; i < qtd; i++)
        {
            Console.WriteLine($"Digite o {i + 1}° numero");
            string num = Console.ReadLine();
            if (!int.TryParse(num, out int res1))
            {
                Console.WriteLine("Digite um número válido");
                i--;
                continue;
            };
            numeros.Add(res1);
            if (numeros.Count < 0)
            {
                return new List<int>(); }
        }
        
        return numeros;
    }
    
    static int Soma(List<int> numeros)
    {
        int soma = 0;
        foreach (int num in numeros)
        {
            soma += num;
        }
        if (soma > 0 ) {return soma;}
        
        return 0;
    }
    static int Subtraçao(List<int> numeros)
    {
        if (numeros.Count < 2) { return 0; }
        int subtraçao = numeros[0];
        bool pr = true;
        foreach (int num in numeros)
        {
            if (pr)
            {
                pr = false;
                continue;
            }

            subtraçao -= num;
        }
        if (typeof(int).Equals(subtraçao.GetType())) { return subtraçao; }
        
        return 1;
    }
    static long Multiplicaçao(List<int> numeros)
    {
        if (numeros.Count < 2) { return 0; }
        int multiplicação = numeros[0];
        foreach (int num in numeros)
        {
            multiplicação *= num;
            Console.WriteLine(multiplicação);
        }
        if (typeof(int).Equals(multiplicação.GetType())) { return multiplicação; }
        
        return 1;
    }
    
    static float Divisão(List<int> numeros)
    {
        if (numeros.Count < 2) { return 0; }
        {
            
        }
        float Divisão = 1;
        foreach (int num in numeros)
        {
            if (num == 0)
            {
                return 0;
            }
            Divisão /= num;
        }
        if (Divisão.GetType() == typeof(float)) { return Divisão; }
        
        return 1;
    }
    static void Main()
    {
        Console.WriteLine("=== CACLULADORA ===");
        while (true){
            Console.WriteLine("Escolha a operação pelo 1° Numero Ex.: (1, 2, 3, 4)");
            
            Console.WriteLine("1 - Soma (+)");
            Console.WriteLine("2 - Subtração (-)");
            Console.WriteLine("3 - Multiplicação (*)");
            Console.WriteLine("4 - Divisão (/)");
            Console.Write("Digite qual operação voce quer: \n");
            string res = Console.ReadLine();
            Console.WriteLine();
            if (!int.TryParse(res, out int res1 ) || res1 >= 5 ||  res1 < 1)
            {
                Console.WriteLine("KKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKKK, TU É BURRO?\n");
                continue;
            };
            List<int>numeros = nums();
            switch (res1)
                { 
                    case 1:
                        Console.WriteLine($"A soma dos números deu {Soma(numeros)}");
                        break;
                    case 2:
                        Console.WriteLine($"A Subtração dos números deu {Subtraçao(numeros)}");
                        break;
                    case 3:
                        Console.Write($"A Multiplicação dos números deu {Multiplicaçao(numeros)}");
                        break; 
                    case 4:
                        Console.Write($"A Divisão dos números deu {Divisão(numeros)}");
                        break;
                }
            Console.WriteLine();
            Console.WriteLine("Deseja continuar? (s/n)");
            ConsoleKeyInfo keyInfo = Console.ReadKey();
            Console.WriteLine();
            if (keyInfo.Key == ConsoleKey.S)
            {
                continue;
            }
            Console.WriteLine("Encerrando...");
            Thread.Sleep(3000);
            break;
            
        }
    }
    
}