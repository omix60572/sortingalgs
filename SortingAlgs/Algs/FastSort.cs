using SortingAlgs.Helpers;

namespace SortingAlgs.Algs;

// Переворачиваем массив
public class FastSort : ISort
{
    public IEnumerable<int> GetSortedArray(IEnumerable<int> targetArray)
    {
        var resultArray = targetArray.ToArray();

        Console.Write("\nПроцесс сортировки (быстрая сортировка, переворачиваем массив):\n\n");
        // Выводим исходный массив
        Printer.PrintArray(targetArray);

        var leftIndex = 0;
        var rightIndex = resultArray.Length - 1;

        while (leftIndex < rightIndex)
        {
            int k = resultArray[leftIndex];
            resultArray[leftIndex] = resultArray[rightIndex];
            resultArray[rightIndex] = k;

            leftIndex++;
            rightIndex--;

            // Выводим процесс сортировки элементов
            Printer.PrintArray(resultArray);
        }

        Printer.PrintArray(resultArray, "\n\nБыстрая сортировка (переворачиваем массив), отсортированный массив:");
        return resultArray;
    }
}
