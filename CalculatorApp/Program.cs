using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Введите первое число или q для выхода:");
            string s1 = Console.ReadLine();

            if (s1 == "q")
                break;

            double a = Convert.ToDouble(s1);

            Console.WriteLine("Введите операцию (+, -, *, /):");
            string op = Console.ReadLine();

            if (op == "q")
                break;

            Console.WriteLine("Введите второе число или q для выхода:");
            string s2 = Console.ReadLine();

            if (s2 == "q")
                break;

            double b = Convert.ToDouble(s2);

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
                    Console.WriteLine("На ноль делить нельзя");
                else
                    Console.WriteLine("Результат: " + (a / b));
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