internal class Program
{
    private static void Main(string[] args)
    {
        double vhr, idade1, idade2, idade3, media, soma, valorpp, vlordahr1, vlordahr2, vlordahr3;

        Console.WriteLine("informe o valor da herança:");
        vhr = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a primeira idade:");
        idade1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a segunda idade:");
        idade2 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a terceira idade:");
        idade3 = double.Parse(Console.ReadLine());

        soma = idade1 + idade2 + idade3;

        valorpp = vhr / soma;

        vlordahr1 = valorpp * idade1;
        vlordahr2 = valorpp * idade2;
        vlordahr3 = valorpp * idade3;

        Console.WriteLine($"O valor da herança é: {vhr}");
        Console.WriteLine("A primeira pessoa receberá: " + vlordahr1);
        Console.WriteLine("A segunda pessoa receberá: " + vlordahr2); 
        Console.WriteLine("A terceira pessoa receberá: " + vlordahr3);
        

        
    }
}