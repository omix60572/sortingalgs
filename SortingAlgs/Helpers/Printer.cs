namespace SortingAlgs.Helpers;

public static class Printer
{
    public static void PrintArray<T>(IEnumerable<T> array, string message = "", string divider = "\t")
    {
        if (!string.IsNullOrEmpty(message))
            Console.WriteLine(message);

        Console.WriteLine($"{string.Join(divider, array)}");
    }
}
