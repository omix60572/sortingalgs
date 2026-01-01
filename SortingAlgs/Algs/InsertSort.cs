using SortingAlgs.Helpers;

namespace SortingAlgs.Algs;

public class InsertSort : ISort
{
    public IEnumerable<int> GetSortedArray(IEnumerable<int> targetArray)
    {
        var resultArray = targetArray.ToArray();
        Console.Write("\nПроцесс сортировки (сортировка вставками):\n\n");

        // Выводим исходный массив
        Printer.PrintArray(targetArray);

        for (var i = 0; i < resultArray.Length; i++)
        {
            // Выбираем элемент который поставим на нужное место
            // По этому элементу будет отделена отсортированная часть массива от неотсортированной
            var key = resultArray[i];
            var j = i;

            var isSwappedAny = false;
            // Пока выбранный элемент (key) меньше других то его смещаем на j-1 позицию
            while (j > 0 && resultArray[j - 1] > key)
            {
                int k = resultArray[j - 1];
                resultArray[j - 1] = resultArray[j];
                resultArray[j] = k;

                isSwappedAny = true;
                j--;

                // Выводим прогресс
                Printer.PrintArray(resultArray);
            }

            // Выбранный ранее элемент ставим на место
            // Если мы до этого вообще сдвинулись куда нибудь
            if (isSwappedAny)
            {
                resultArray[j] = key;

                // Выводим прогресс
                Printer.PrintArray(resultArray);
            }

            Console.WriteLine($"Закончили работу с индексом i={i}");
        }

        Printer.PrintArray(resultArray, "\n\nСортировка вставками, отсортированный массив:");
        return resultArray;
    }
}
