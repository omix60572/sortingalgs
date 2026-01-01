using SortingAlgs.Helpers;

namespace SortingAlgs.Algs;

public class BubbleSortEnhanced : ISort
{
    public IEnumerable<int> GetSortedArray(IEnumerable<int> targetArray)
    {
        Console.Write("\nПроцесс сортировки (пузырьковая сортировка, enhanced):\n");
        var resultArray = targetArray.ToArray();

        // Выводим исходный массив
        Printer.PrintArray(resultArray);

        for (var i = 0; i < resultArray.Length - 1; i++)
        {
            var swapped = false;
            for (var j = 0; j < resultArray.Length - i - 1; j++) // Берем только неотсортированную часть
            {
                if (resultArray[j] > resultArray[j + 1])
                {
                    int k = resultArray[j];
                    resultArray[j] = resultArray[j + 1];
                    resultArray[j + 1] = k;

                    // Выводим прогресс сортировки
                    Printer.PrintArray(resultArray);
                    swapped = true;
                }
            }

            // Улучшение, если не поменяли местами ни одного элемента, то дальше уже нет смысла во внешнем цикле
            if (!swapped)
                break;
        }

        Printer.PrintArray(resultArray, "\n\nПузырьковая сортировка (enhanced), отсортированный массив:");
        return resultArray;
    }
}
