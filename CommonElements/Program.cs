string[] firstArray = Console.ReadLine()
    .Split();
string[] secondArray = Console.ReadLine()
    .Split();

foreach (string firstElement in firstArray)
{
    foreach (string secondElement in secondArray)
    {
        if (firstElement == secondElement)
        {
            Console.WriteLine(firstElement);
        }
    }
}