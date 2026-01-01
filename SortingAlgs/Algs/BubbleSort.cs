using SortingAlgs.Helpers;

namespace SortingAlgs.Algs;

public class BubbleSort : ISort
{
    public IEnumerable<int> GetSortedArray(IEnumerable<int> targetArray)
    {
        Console.Write("\nПроцесс сортировки (пузырьковая сортировка):\n\n");
        var resultArray = targetArray.ToArray();

        // Выводим исходный массив
        Printer.PrintArray(resultArray);

        for (var i = 0; i < resultArray.Length - 1; i++)
        {
            for (var j = 0; j < resultArray.Length - i - 1; j++) // Берем только неотсортированную часть
            {
                if (resultArray[j] > resultArray[j + 1])
                {
                    int k = resultArray[j];
                    resultArray[j] = resultArray[j + 1];
                    resultArray[j + 1] = k;

                    // Выводим прогресс сортировки
                    Printer.PrintArray(resultArray);
                }
            }
        }

        Printer.PrintArray(resultArray, "\n\nПузырьковая сортировка, отсортированный массив:");
        return resultArray;
    }
}
