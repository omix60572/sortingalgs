using SortingAlgs.Algs;
using SortingAlgs.Helpers;

static void makeSort(ISort sort)
{
    var targetArray = ArrayRandomizer.GetIntArray(arrayLength: 6, min: -100, max: 100);
    Printer.PrintArray(targetArray, "Исходный массив:");
    Console.WriteLine();

    var _ = sort.GetSortedArray(targetArray);
    Console.WriteLine();
}

while (true)
{
    Console.Write(
        """
        Доступные алгоритмы сортировки:
        1) Пузырьковая сортировка
        2) Пузырьковая сортировка (enhanced)
        3) Сортировка выбором
        4) Быстрая сортировка (переворачиваем массив)
        5) Сортировка вставками
        """);

    Console.Write("\n\nВыберете пункт меню:");

    var userInputStr = Console.ReadLine();
    Console.WriteLine();

    if (int.TryParse(userInputStr, out var parsedInt))
    {
        switch (parsedInt)
        {
            case 1:
            {
                makeSort(new BubbleSort());
                break;
            }

            case 2:
            {
                makeSort(new BubbleSortEnhanced());
                break;
            }

            case 3:
            {
                makeSort(new SelectionSort());
                break;
            }

            case 4:
            {
                makeSort(new FastSort());
                break;
            }

            case 5:
            {
                makeSort(new InsertSort());
                break;
            }

            default:
            {
                Console.WriteLine("Некорректный выбор");
                break;
            }
        }
    }
    else
    {
        Console.WriteLine("Некорректный ввод");
    }

    Console.WriteLine("Нажмите Enter чтобы продолжить...");
    Console.ReadLine();
    Console.Clear();
}

