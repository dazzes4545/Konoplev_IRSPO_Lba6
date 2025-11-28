//try {
//    Console.WriteLine("Введите первое число");
//    int x = Convert.ToInt32(Console.ReadLine());
//    int y = int.Parse(Console.ReadLine());
//    Console.WriteLine(x / y);
//} catch (DivideByZeroException ex)
//{
//    Console.WriteLine($"Ошибка: {ex}");
//} catch (FormatException ex)
//{
//    Console.WriteLine($"Ошибка: {ex}");
//}
//Console.WriteLine("конец программы");

//Console.Write("Введите первое число ");
//double num1 = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите второе число ");
//double num2 = Convert.ToDouble(Console.ReadLine());
//Console.Write("Введите знак ");
//string oper = Console.ReadLine();
//double res = 0;

//try
//{
//    switch (oper)
//    {
//        case "+": res = num1 + num2; break;
//        case "-": res = num1 - num2; break;
//        case "*": res = num1 * num2; break;
//        case "/": 
//            if(num2  == 0)
//            {
//                throw new DivideByZeroException "нелштзя денлить на 0";

//            } res = num1 / num2;  break;
//        default: Console.WriteLine("Нет такого"); break;
//    }
//} catch(FormatException ex) { Console.WriteLine($"Ошибка ввода: {ex}");
//} catch (DivideByZeroException ex) {
//    Console.WriteLine(ex.Message);
//} finally { Console.WriteLine(); }

//double add (double a, double b)
//{
//    return a * b;
//}
//double a = 4.5;
//double b = 2.5;
//double answer = add(a, b);
//Console.WriteLine($"{a}+{b}={answer}");


//int num = 12;
//Console.WriteLine(num.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now  = DateTime.Now;
//Console.WriteLine(now.ToString());
//object obj = new();
//Console.WriteLine(obj.ToString());

//Console.Write("Какой макс балл по дисциплинам? ");
//string intput = Console.ReadLine();
//if (int.TryParse(intput, out int count))
//{
//    Console.WriteLine($"Это {count} баллов.");
//} else
//{
//    Console.WriteLine("НЕВЕРНЫЙ ВВОД!!!!!");
//}

//Console.Write("Введите сумму ");
//string am = Console.ReadLine();
//try
//{
//    decimal amValue = decimal.Parse(am);

//} catch (FormatException) when (am.Contains("$"))
//{
//    Console.WriteLine("В суммах нельзя испольовать доллар");
//} catch (FormatException)
//{

//    Console.WriteLine("Суммы должны содержать только цирфы");
//}

//try
//{
//    checked
//    {
//        int x = int.MaxValue - 1;
//        Console.WriteLine($"Initial value: {x}");
//        x++;
//        Console.WriteLine($"After incr.: {x}");
//        x++;
//        Console.WriteLine($"After incr.: {x}");
//        x++;
//        Console.WriteLine($"After incr.: {x}");
//    }
//} catch (OverflowException)
//{
//    Console.WriteLine("...");
//}


//ЗАД 1
