//щом искаме да четем числата на един ред -> Split

double[] numbers = Console.ReadLine()
    .Split()
    .Select(double.Parse)
    .ToArray();

foreach (var number in numbers)
{
    double result = Math.Round(number, 0, MidpointRounding.AwayFromZero);
    Console.WriteLine($"{number} => {result}");
}