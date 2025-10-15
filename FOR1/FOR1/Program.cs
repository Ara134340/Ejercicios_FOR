internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese cantidad de triángulos: ");
        int n = int.Parse(Console.ReadLine());
        int mayor12 = 0;



        for (int f = 1; f <= n; f++)
        {
            Console.Write($"Ingrese base del triángulo {f}: ");
            int Base = int.Parse(Console.ReadLine());


            Console.Write($"Ingrese altura del triángulo {f}: ");
            int altura = int.Parse(Console.ReadLine());



            int superficie = (Base * altura) / 2;


            Console.WriteLine($"Base: {Base}, Altura: {altura}, Superficie: {superficie}");

            if (superficie > 12)
            {
                mayor12 = mayor12 + 1;
            }
        }



        Console.WriteLine($"Triángulos con superficie > 12: {mayor12}");
    }
}