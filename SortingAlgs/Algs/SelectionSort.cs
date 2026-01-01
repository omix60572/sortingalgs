using SortingAlgs.Helpers;

namespace SortingAlgs.Algs;

public class SelectionSort : ISort
{
    public IEnumerable<int> GetSortedArray(IEnumerable<int> targetArray)
    {
        var resultArray = targetArray.ToArray();
        Console.Write("\nПроцесс сортировки (сортировка выбором):\n\n");

        // Выводим исходный массив
        Printer.PrintArray(targetArray);

        for (var i = 0; i < resultArray.Length - 1; i++)
        {
            var minIndex = i; // Индекс минимального элемента
            for (var j = i + 1; j < resultArray.Length; j++) // Определяем минимальный элемент
            {
                if (resultArray[j] < resultArray[minIndex])
                {
                    minIndex = j;
                }
            }

            // Ставим текущий минимальный элемент на нужное место
            int k = resultArray[i];
            resultArray[i] = resultArray[minIndex];
            resultArray[minIndex] = k;

            // Выводим прогресс
            Printer.PrintArray(resultArray);
        }

        Printer.PrintArray(resultArray, "\n\nСортировка выбором, отсортированный массив:");
        return resultArray;
    }
}
