namespace OOP_Labb1_ExtraUppgifter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle circle1 = new Circle(5);
            Circle circle2 = new Circle(6);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Arean av en circle med radien {circle1._radie} är ungefär: {Math.Round(circle1.GetArea(), 2)}");
            Console.WriteLine($"Arean av en circle med radien {circle2._radie} är ungefär: {Math.Round(circle2.GetArea(), 2)}");

            Console.WriteLine();

            Console.WriteLine($"Omkretsen på en circle med radien {circle1._radie} är ungefär: {Math.Round(circle1.GetCirucumference(), 2)}");
            Console.WriteLine($"Omkretsen på en circle med radien {circle2._radie} är ungefär: {Math.Round(circle2.GetCirucumference(), 2)}");

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Volymen av en sfär med radien {circle1._radie} är ungefär: {Math.Round(circle1.GetSphereVolume(), 2)}");
            Console.WriteLine($"Volymen av en sfär med radien {circle2._radie} är ungefär: {Math.Round(circle2.GetSphereVolume(), 2)}");

            Console.WriteLine();
            Console.ForegroundColor= ConsoleColor.Magenta;

            Triangle triangle1 = new Triangle(5, 4, 7);
            Triangle triangle2 = new Triangle(7, 6, 2);

            Console.WriteLine($"Arean av en triangel med med basen {triangle1._floor} och höjden {triangle1._height} är ungefär: {triangle1.GetArea()}");
            Console.WriteLine($"Arean av en triangel med med basen {triangle2._floor} och höjden {triangle2._height} är ungefär: {triangle2.GetArea()}");

            Console.WriteLine();

            Console.WriteLine($"Omkretsen på den första triangeln är: {triangle1.GetCircumference()}");
            Console.WriteLine($"Omkretsen på den andra triangeln är: {triangle2.GetCircumference()}");

            Console.ResetColor();

            
        }
    }
}
