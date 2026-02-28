using System.Globalization;

int[] numbers = Console.ReadLine()
    .Split()
    .Select(int.Parse)
    .ToArray();

int bestSequenceSize = 0;

for (int i = 0; i < numbers.Length; i++)
{
    int currentNumber = numbers[i];
    int sequenceSize = 1;

    for (int j = i + 1; j < numbers.Length; j++)
    {
        int rightNum = numbers[j];

        if (currentNumber == rightNum)
        {
            sequenceSize += 1;
        }
        else
        {
            break;
        }
    }
    if (sequenceSize > bestSequenceSize)
    {
        bestSequenceSize = sequenceSize;
        bestSequenceSize = currentNumber;
    }

}
for (int i = 0; i < bestSequenceSize; i++)
{
    Console.WriteLine($"{bestSequenceSize} ");
}
Console.WriteLine();