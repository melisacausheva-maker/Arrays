int size = int.Parse(Console.ReadLine());

int[] firstArray = new int[size];
int[] secondArray = new int[size];

for (int i = 0; i < size; i++)
{
    int[] numbers = Console.ReadLine()
        .Split()
        .Select(int.Parse)
        .ToArray();

    int firstNumber = numbers[0];
    int secondNumber = numbers[1];

    if (i % 2 == 0)
    {
        firstArray[i] = firstNumber;
        secondArray[i] = secondNumber;
    }
    else
    {
        firstArray[i] = secondNumber;
        secondArray[i] = firstNumber;
    }
}
Console.WriteLine(string.Join(" ", firstArray));
Console.WriteLine(string.Join(" ", secondArray));