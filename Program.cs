using System;
using System.Diagnostics;

namespace LabWork
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Отгадай ответ (Вариант 4)");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlayGameVariant4();
                        break;
                    case "2":
                        ShowAuthor();
                        break;
                    case "3":
                        ArraySorting();
                        break;
                    case "4":
                        isRunning = ExitProgram();
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню. Нажмите Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static bool ExitProgram()
        {
            while (true)
            {
                Console.Write("Вы уверены, что хотите выйти? (д/н): ");
                string answer = Console.ReadLine().ToLower();

                if (answer == "д") return false;
                if (answer == "н") return true;
                Console.WriteLine("Ошибка! Введите 'д' или 'н'.");
            }
        }
        static void PlayGameVariant4()
        {
            Console.Clear();
            Console.WriteLine("=== ИГРА 'ОТГАДАЙ ОТВЕТ' (Вариант 4) ===");
            Console.WriteLine("Функция: f = (cos^7(pi) + sqrt(ln(b^4))) / sin(pi/2 + a)\n");

            double a, b, correctAnswer;

            while (true)
            {
                a = GetValidNumber("Введите a (например 0.5): ");
                b = GetValidNumber("Введите b (по модулю >= 1, например 2 или -3): ");

                string error;
                if (TryCalculateVariant4(a, b, out correctAnswer, out error))
                {
                    break;
                }
                else
                {
                    Console.WriteLine(error);
                    Console.WriteLine("Попробуйте ввести значения еще раз.\n");
                }
            }

            GuessAnswer(correctAnswer);

            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
        }

        static void ShowAuthor()
        {
            Console.Clear();
            Console.WriteLine("=== ОБ АВТОРЕ ===");
            Console.WriteLine("ФИО: Варламова Ксения Алексеевна");
            Console.WriteLine("Группа: 6103-090301D");
            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
        }

        static void ArraySorting()
        {
            Console.Clear();
            Console.WriteLine("=== СОРТИРОВКА МАССИВА ===");
            
            int length = GetArrayLength();
            int[] originalArray = CreateAndFillArray(length);

            Console.WriteLine("\nИсходный массив:");
            PrintArray(originalArray);

            int[] bubbleArray = CopyArray(originalArray);
            Stopwatch timerBubble = new Stopwatch();

            timerBubble.Start();
            bubbleArray = BubbleSort(bubbleArray);
            timerBubble.Stop();

            Console.WriteLine("\nМассив после сортировки пузырьком:");
            PrintArray(bubbleArray);
            Console.WriteLine($"Время выполнения: {timerBubble.ElapsedMilliseconds} мс");

            int[] shellArray = CopyArray(originalArray);
            Stopwatch timerShell = new Stopwatch();

            timerShell.Start();
            shellArray = ShellSort(shellArray);
            timerShell.Stop();

            Console.WriteLine("\nМассив после сортировки Шелла:");
            PrintArray(shellArray);
            Console.WriteLine($"Время выполнения: {timerShell.ElapsedMilliseconds} мс");

            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
        }

        static double GetValidNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                
                if (double.TryParse(input, out double result))
                {
                    return result;
                }
                Console.WriteLine("Ошибка: введите число.");
            }
        }

        static bool TryCalculateVariant4(double a, double b, out double result, out string errorMessage)
        {
            result = 0;
            errorMessage = "";

            double bPow4 = Math.Pow(b, 4);
            if (bPow4 == 0)
            {
                errorMessage = "Ошибка: b не может быть равно 0.";
                return false;
            }

            double lnValue = Math.Log(bPow4);
            if (lnValue < 0)
            {
                errorMessage = "Ошибка: ln(b^4) отрицательный. Введите b по модулю >= 1.";
                return false;
            }

            double denominator = Math.Sin(Math.PI / 2 + a);
            if (Math.Abs(denominator) < 0.000001)
            {
                errorMessage = "Ошибка: деление на ноль.";
                return false;
            }

            double numerator = Math.Pow(Math.Cos(Math.PI), 7) + Math.Sqrt(lnValue);
            result = numerator / denominator;
            return true;
        }

        static void GuessAnswer(double correctAnswer)
        {
            correctAnswer = Math.Round(correctAnswer, 2);
            int attempts = 3;
            bool isWon = false;

            Console.WriteLine("\nУ вас 3 попытки угадать ответ.");

            while (attempts > 0 && !isWon)
            {
                Console.Write($"Попытка {4 - attempts}. Ваш ответ: ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out double userAnswer))
                {
                    if (Math.Round(userAnswer, 2) == correctAnswer)
                    {
                        Console.WriteLine("Поздравляю! Вы угадали!");
                        isWon = true;
                    }
                    else
                    {
                        attempts--;
                        if (attempts > 0) Console.WriteLine($"Неверно. Осталось попыток: {attempts}");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка ввода! Введите число. Попытка не засчитана.");
                }
            }

            if (!isWon) Console.WriteLine($"Вы проиграли. Правильный ответ: {correctAnswer}");
        }

        static int GetArrayLength()
        {
            int length = 0;
            while (length <= 0)
            {
                Console.Write("Введите размер массива (n > 0): ");
                if (!int.TryParse(Console.ReadLine(), out length) || length <= 0)
                {
                    Console.WriteLine("Ошибка: введите целое число больше 0.");
                }
            }
            return length;
        }

        static int[] CreateAndFillArray(int length)
        {
            int[] arr = new int[length];
            Random rnd = new Random();
            for (int i = 0; i < length; i++)
            {
                arr[i] = rnd.Next(-1000, 1000);
            }
            return arr;
        }

        static int[] CopyArray(int[] original)
        {
            int[] copy = new int[original.Length];
            for (int i = 0; i < original.Length; i++)
            {
                copy[i] = original[i];
            }
            return copy;
        }

        static void PrintArray(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                return;
            }
            
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }

        static int[] BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            return arr;
        }

        static int[] ShellSort(int[] arr)
        {
            int step = arr.Length / 2;
            while (step > 0)
            {
                for (int i = step; i < arr.Length; i++)
                {
                    int j = i;
                    while (j >= step && arr[j - step] > arr[j])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j - step];
                        arr[j - step] = temp;
                        j -= step;
                    }
                }
                step /= 2;
            }
            return arr;
        }
    }
}
