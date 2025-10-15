internal class Program
{
    private static void Main(string[] args)
    {
        int[] numeros = new int[10];

        for (int f = 0; f < 10; f++)
        {
            Console.Write($"Ingrese número {f + 1}: ");
            numeros[f] = int.Parse(Console.ReadLine());
        }



        int suma = 0;
        for (int f = 5; f < 10; f++)
        {
            suma = suma + numeros[f];
        }

        Console.WriteLine($"Suma de los últimos 5 valores: {suma}");
    }
}