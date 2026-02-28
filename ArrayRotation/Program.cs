string[] array = Console.ReadLine()
    .Split();

int rotations = int.Parse(Console.ReadLine());

for (int rotation = 0; rotation < rotations; rotation++)
{
    string firstElement = array[0];

    for (int i = 1; i < array.Length; i++)
    {
        array[i - 1] = array[i];
    }

    array[array.Length - 1] = firstElement;
}

foreach (var element in array)
{
    Console.WriteLine($"{element}");
}
Console.WriteLine();