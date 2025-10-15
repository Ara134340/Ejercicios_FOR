internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese un número del 1 al 10: ");
        int numero = int.Parse(Console.ReadLine());



        for (int f = 1; f <= 13; f++)
        {
            int resultado = numero * f;
            Console.WriteLine($"{numero} x {f} = {resultado}");
        }
    }
}