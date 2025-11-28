namespace DZ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //zad1
            //    while (true)
            //    {
            //        Console.Write("Введите первое число: ");
            //        string input1 = Console.ReadLine();
            //        if (input1 == "exit")
            //        {
            //            break;
            //        }
            //        double x = Convert.ToDouble(input1);
            //        Console.Write("Введите второе число: ");
            //        string input2 = Console.ReadLine();
            //        if (input2 == "exit")
            //        {
            //            break;
            //        }
            //        double y = Convert.ToDouble(input2);

            //        Console.Write("Введите операцию (+, -, *, /, ^): ");
            //        string operation = Console.ReadLine();
            //        if (operation.ToLower() == "exit")
            //        {
            //            break;
            //        }

            //        double result = 0;

            //        switch (operation)
            //        {
            //            case "+":
            //                result = Plus(x, y);
            //                break;
            //            case "-":
            //                result = Minus(x, y);
            //                break;
            //            case "*":
            //                result = Umnozit(x, y);
            //                break;
            //            case "/":
            //                result = Razdelit(x, y);
            //                break;
            //            case "^":
            //                result = Stepen(x, y);
            //                break;
            //            default:
            //                Console.WriteLine("Неизвестная операция!");
            //                continue;
            //        }

            //        Console.WriteLine($"Результат: {result}");
            //    }

            //    Console.WriteLine("Программа завершена");



            //    static double Plus(double a, double b) => a + b;
            //    static double Minus(double a, double b) => a - b;
            //    static double Umnozit(double a, double b) => a * b;
            //    static double Razdelit(double a, double b) => a / b;
            //    static double Stepen(double a, double b) => Math.Pow(a, b);
            //}

            //zad3
            //Console.Write("Введите делимое: ");
            //double x = Convert.ToDouble(Console.ReadLine());

            //double y;
            //while (true)
            //{
            //    Console.Write("Введите делитель: ");
            //    string input = Console.ReadLine();
            //    y = Convert.ToDouble(input);

            //    if (y == 0)
            //    {
            //        Console.WriteLine("На ноль делить нельзя. Повторите ввод делителя.");
            //    } else { break; }
            //}

            //Console.WriteLine($"Результат: {x / y}");

            //zad4
            int num;
            while (true)
            {
                try
                {
                    Console.Write("Введите целое число: ");
                    string input = Console.ReadLine();
                    num = Convert.ToInt32(input);
                    break;
                }
                catch (Exception)
                {
                    Console.WriteLine("ВВЕДИТЕ ЦЕЛОЕ ЧИСЛО");
                }
            }

            Console.WriteLine($"Вы веpно ввели: {num}");

        }
    }
}

