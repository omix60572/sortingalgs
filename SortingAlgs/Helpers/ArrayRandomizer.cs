namespace SortingAlgs.Helpers;

public static class ArrayRandomizer
{
    public static IEnumerable<int> GetIntArray(int arrayLength, int min, int max)
    {
        if (min > max)
            throw new ArgumentException("Min value greater than max value");

        var arr = new int[arrayLength];
        var rnd = new Random();

        for (int i = 0; i < arrayLength; i++)
            arr[i] = rnd.Next(min, max);

        return arr;
    }
}
