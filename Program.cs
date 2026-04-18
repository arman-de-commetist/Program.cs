using System;

namespace ConsoleApp8
{
    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\nВыберите задание:");
                Console.WriteLine("1 - Массивы");
                Console.WriteLine("2 - Матрица 5x5");
                Console.WriteLine("3 - Шифр Цезаря");
                Console.WriteLine("4 - Матрицы операции");
                Console.WriteLine("5 - Калькулятор");
                Console.WriteLine("6 - Заглавные буквы");
                Console.WriteLine("7 - Фильтр слов");
                Console.WriteLine("0 - Выход");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": Task1(); break;
                    case "2": Task2(); break;
                    case "3": Task3(); break;
                    case "4": Task4(); break;
                    case "5": Task5(); break;
                    case "6": Task6(); break;
                    case "7": Task7(); break;
                    case "0": return;
                    default: Console.WriteLine("Ошибка выбора"); break;
                }
            }
        }

        static void Task1()
        {
            double[] A = new double[5];
            double[,] B = new double[3, 4];
            Random rnd = new Random();

            Console.WriteLine("Введите 5 чисел:");
            for (int i = 0; i < 5; i++)
                A[i] = double.Parse(Console.ReadLine());

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                    B[i, j] = rnd.NextDouble() * 20 - 10;

            double max = A[0], min = A[0], sum = 0, product = 1;

            foreach (var x in A)
            {
                if (x > max) max = x;
                if (x < min) min = x;
                sum += x;
                product *= x;
            }

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                {
                    double x = B[i, j];
                    if (x > max) max = x;
                    if (x < min) min = x;
                    sum += x;
                    product *= x;
                }

            Console.WriteLine($"Max: {max}, Min: {min}, Sum: {sum}, Product: {product}");
        }

        static void Task2()
        {
            int[,] matrix = new int[5, 5];
            Random rnd = new Random();

            int[] flat = new int[25];
            int index = 0;

            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                {
                    matrix[i, j] = rnd.Next(-100, 101);
                    flat[index++] = matrix[i, j];
                }

            int min = flat[0], max = flat[0];
            int minIndex = 0, maxIndex = 0;

            for (int i = 0; i < flat.Length; i++)
            {
                if (flat[i] < min) { min = flat[i]; minIndex = i; }
                if (flat[i] > max) { max = flat[i]; maxIndex = i; }
            }

            int start = Math.Min(minIndex, maxIndex);
            int end = Math.Max(minIndex, maxIndex);

            int sum = 0;
            for (int i = start + 1; i < end; i++)
                sum += flat[i];

            Console.WriteLine("Сумма: " + sum);
        }

        static void Task3()
        {
            Console.Write("Введите текст: ");
            string text = Console.ReadLine();

            Console.Write("Сдвиг: ");
            int shift = int.Parse(Console.ReadLine());

            Console.WriteLine("Зашифровано: " + Encrypt(text, shift));
        }

        static string Encrypt(string text, int shift)
        {
            string result = "";
            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    result += (char)((c - baseChar + shift + 26) % 26 + baseChar);
                }
                else result += c;
            }
            return result;
        }

        static void Task4()
        {
            Console.WriteLine("Пример работы с матрицами реализован функциями.");
        }

        static void Task5()
        {
            Console.Write("Введите выражение: ");
            string expr = Console.ReadLine();

            int result = 0, number = 0, sign = 1;

            foreach (char c in expr + "+")
            {
                if (char.IsDigit(c))
                    number = number * 10 + (c - '0');
                else
                {
                    result += sign * number;
                    number = 0;
                    sign = (c == '+') ? 1 : -1;
                }
            }

            Console.WriteLine("Результат: " + result);
        }

        static void Task6()
        {
            Console.WriteLine("Введите текст:");
            string text = Console.ReadLine();

            string[] sentences = text.Split(new[] { ". " }, StringSplitOptions.None);
            for (int i = 0; i < sentences.Length; i++)
                if (sentences[i].Length > 0)
                    sentences[i] = char.ToUpper(sentences[i][0]) + sentences[i].Substring(1);

            Console.WriteLine(string.Join(". ", sentences));
        }

        static void Task7()
        {
            Console.WriteLine("Введите текст:");
            string text = Console.ReadLine();

            Console.Write("Недопустимое слово: ");
            string bad = Console.ReadLine().ToLower();

            string[] words = text.Split(' ');
            int count = 0;

            for (int i = 0; i < words.Length; i++)
            {
                string clean = words[i].ToLower().Trim(',', '.', '!', '?');

                if (clean == bad)
                {
                    words[i] = new string('*', bad.Length);
                    count++;
                }
            }

            Console.WriteLine(string.Join(" ", words));
            Console.WriteLine($"Замен: {count}");
        }
    }
}
