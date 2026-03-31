using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Введите первое число или q для выхода:");
            string s1 = Console.ReadLine();

            if (s1 == null)
                continue;

            if (s1.ToLower() == "q")
                break;

            double a;
            if (!double.TryParse(s1, out a))
            {
                Console.WriteLine("Ошибка: введено не число");
                Console.WriteLine();
                continue;
            }

            Console.WriteLine("Введите операцию (+, -, *, /) или q для выхода:");
            string op = Console.ReadLine();

            if (op == null)
                continue;

            if (op.ToLower() == "q")
                break;

            Console.WriteLine("Введите второе число или q для выхода:");
            string s2 = Console.ReadLine();

            if (s2 == null)
                continue;

            if (s2.ToLower() == "q")
                break;

            double b;
            if (!double.TryParse(s2, out b))
            {
                Console.WriteLine("Ошибка: введено не число");
                Console.WriteLine();
                continue;
            }

            if (op == "+")
            {
                Console.WriteLine("Результат: " + (a + b));
            }
            else if (op == "-")
            {
                Console.WriteLine("Результат: " + (a - b));
            }
            else if (op == "*")
            {
                Console.WriteLine("Результат: " + (a * b));
            }
            else if (op == "/")
            {
                if (b == 0)
                {
                    Console.WriteLine("На ноль делить нельзя");
                }
                else
                {
                    Console.WriteLine("Результат: " + (a / b));
                }
            }
            else
            {
                Console.WriteLine("Неизвестная операция");
            }

            Console.WriteLine();
        }

        Console.WriteLine("Программа завершена");
    }
}