double[] numbers = Console.ReadLine()
    .Split()
    .Select(double.Parse)
    .ToArray();

double[] reversed = numbers
    .Reverse()
    .ToArray();

foreach (var number in reversed)
{
    Console.WriteLine(number);
}