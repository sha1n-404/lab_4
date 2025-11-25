using System;
using System.Diagnostics;
using System.Text;

namespace Lab4_Variant1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Устанавливаем кодировку, чтобы украинские буквы отображались корректно
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n--- Лабораторна робота №4 ---");
                Console.WriteLine("1. Завдання 1 (Спільне: порівняння швидкості)");
                Console.WriteLine("2. Завдання 2 (Варіант 1: пошук '*' та додавання '!')");
                Console.WriteLine("0. Вихід");
                Console.Write("Виберіть пункт: ");
                
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunCommonTask();
                        break;
                    case "2":
                        RunVariant1();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }

        // ==========================================
        // ЗАВДАННЯ 1
        // ==========================================
        static void RunCommonTask()
        {
            Console.WriteLine("\n--- Завдання 1 ---");
            // Тестові значення N згідно з завданням
            int[] testValues = { 10000, 20000, 50000 }; 
            
            Console.WriteLine($"{"N",-10} | {"Str Append (ms)",-15} | {"Str Prepend (ms)",-16} | {"SB Append (ms)",-15} | {"SB Insert (ms)",-15}");
            Console.WriteLine(new string('-', 80));

            foreach (int n in testValues)
            {
                long t1 = MeasureTime(() => Method1_StringAppend(n));
                long t2 = MeasureTime(() => Method2_StringPrepend(n));
                long t3 = MeasureTime(() => Method3_SbAppend(n));
                long t4 = MeasureTime(() => Method4_SbInsert(n));

                Console.WriteLine($"{n,-10} | {t1,-15} | {t2,-16} | {t3,-15} | {t4,-15}");
            }
            Console.WriteLine("\nПримітка: При великих N методи string працюють дуже повільно через копіювання пам'яті.");
        }

        static long MeasureTime(Action action)
        {
            Stopwatch sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        // 1. String: додавання в кінець 
        static void Method1_StringAppend(int n)
        {
            string s = "";
            // створюємо і присвоюємо 1, робимо перевірку що і меньше або = н (якщо так виконуємо цикл), також добовляєм до і +1
            for (int i = 1; i <= n; i++)
            {
                s += i + " ";
            }
        }

        // 2. String: додавання в початок 
        static void Method2_StringPrepend(int n)
        {
            string s = "";
            for (int i = n; i >= 1; i--)
            {
                s = i + " " + s;
            }
        }

        // 3. StringBuilder: додавання в кінець
        static void Method3_SbAppend(int n)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 1; i <= n; i++)
            {
                sb.Append(i).Append(" ");
            }
            string res = sb.ToString();
        }

        // 4. StringBuilder: вставка в початок
        static void Method4_SbInsert(int n)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = n; i >= 1; i--)
            {
                sb.Insert(0, i + " ");
            }
            string res = sb.ToString();
        }

        // ==========================================
        // ЗАВДАННЯ 2 (ВАРІАНТ 1)
        // ==========================================
        static void RunVariant1()
        {
            Console.WriteLine("\n--- Завдання 2 (Варіант 1) ---");
            Console.WriteLine("Умова: Знайти перше входження '*', порахувати кількість '*', додати стільки ж '!' у кінець.");
            
            Console.Write("Введіть рядок (обов'язково з символом '*'): ");
            string input = Console.ReadLine();

            // Перевірка на наявність '*' (хоча в умові сказано "Відомо, що є", краще перевірити)
            if (input.IndexOf('*') == -1)
            {
                Console.WriteLine("Помилка: Рядок не містить символу '*'.");
                return;
            }

            // 1. Знайти номер першого входження
            int firstIndex = input.IndexOf('*');

            // 2. Порахувати кількість усіх входжень (n)
            int countN = 0;
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == '*')
                {
                    countN++;
                }
            }

            Console.WriteLine($"\nНомер першого входження '*' (index): {firstIndex}");
            Console.WriteLine($"Кількість символів '*' (n): {countN}");

            // 3. Додати n підряд символів '!' у кінець рядка
            string exclamationMarks = new string('!', countN); 
            
            // Виконуємо додавання 
            string result = input + exclamationMarks;

            Console.WriteLine($"\nРезультат: {result}");
        }
    }
}