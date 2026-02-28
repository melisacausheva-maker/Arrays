int[] numbers = Console.ReadLine()
    .Split()
    .Select(int.Parse)
    .ToArray();

for (int i = 0; i < numbers.Length; i++)
{
    int currNum = numbers[i];
    bool isTopNum = true;

    for (int j = i + 1; j < numbers.Length; j++)
    {
        int rightNum = numbers[j];

        if (currNum <= rightNum)
        {
            isTopNum = false;
            break;
        }
    }
    if (isTopNum)
    {
        Console.WriteLine($"{currNum} ");
    }
}
Console.WriteLine();