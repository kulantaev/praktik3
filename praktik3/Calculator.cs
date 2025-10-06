using System;

namespace CalculatorApp
{
    public class Calculator
    {
        public void Run()
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("Выберите операцию (0-8): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "0":
                        Console.WriteLine("Выход из программы. До свидания!");
                        return;
                    case "1":
                        Addition();
                        break;
                    case "2":
                        Subtraction();
                        break;
                    case "3":
                        Multiplication();
                        break;
                    case "4":
                        Division();
                        break;
                    case "5":
                        Power();
                        break;
                    case "6":
                        SquareRoot();
                        break;
                    case "7":
                        Modulus();
                        break;
                    case "8":
                        QuadraticEquation();
                        break;
                    default:
                        Console.WriteLine("Неверный выбор! Попробуйте снова.");
                        break;
                }

                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private void DisplayMenu()
        {
            Console.WriteLine("=".PadRight(50, '='));
            Console.WriteLine("Калькулятор");
            Console.WriteLine("=".PadRight(50, '='));
            Console.WriteLine("Выберите операцию:");
            Console.WriteLine("1. Сложение (+)");
            Console.WriteLine("2. Вычитание (-)");
            Console.WriteLine("3. Умножение (*)");
            Console.WriteLine("4. Деление (/)");
            Console.WriteLine("5. Возведение в степень (^)");
            Console.WriteLine("6. Квадратный корень (√)");
            Console.WriteLine("7. Остаток от деления (%)");
            Console.WriteLine("8. Решение квадратного уравнения");
            Console.WriteLine("0. Выход");
            Console.WriteLine("=".PadRight(50, '='));
        }

        private void Addition()
        {
            Console.WriteLine("Сложение");
            try
            {
                Console.Write("Введите первое число: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double b = Convert.ToDouble(Console.ReadLine());
                double result = a + b;
                Console.WriteLine($"Результат: {a} + {b} = {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Введите корректные числа.");
            }
        }

        private void Subtraction()
        {
            Console.WriteLine("Вычитание");
            try
            {
                Console.Write("Введите первое число: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double b = Convert.ToDouble(Console.ReadLine());
                double result = a - b;
                Console.WriteLine($"Результат: {a} - {b} = {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Введите корректные числа.");
            }
        }

        private void Multiplication()
        {
            Console.WriteLine("Умножение");
            try
            {
                Console.Write("Введите первое число: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double b = Convert.ToDouble(Console.ReadLine());
                double result = a * b;
                Console.WriteLine($"Результат: {a} * {b} = {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Введите корректные числа.");
            }
        }

        private void Division()
        {
            Console.WriteLine("Деление");
            try
            {
                Console.Write("Введите делимое: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите делитель: ");
                double b = Convert.ToDouble(Console.ReadLine());

                if (b == 0)
                {
                    Console.WriteLine("Ошибка! Деление на ноль невозможно.");
                }
                else
                {
                    double result = a / b;
                    Console.WriteLine($"Результат: {a} / {b} = {result}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Введите корректные числа.");
            }
        }

        private void Power()
        {
            Console.WriteLine("Возведение в степень");
            try
            {
                Console.Write("Введите основание: ");
                double baseNum = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите степень: ");
                double exponent = Convert.ToDouble(Console.ReadLine());
                double result = Math.Pow(baseNum, exponent);
                Console.WriteLine($"Результат: {baseNum} ^ {exponent} = {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Введите корректные числа.");
            }
        }

        private void SquareRoot()
        {
            Console.WriteLine("Квадратный корень");
            try
            {
                Console.Write("Введите число: ");
                double number = Convert.ToDouble(Console.ReadLine());

                if (number < 0)
                {
                    Console.WriteLine("Ошибка! Нельзя извлечь корень из отрицательного числа.");
                }
                else
                {
                    double result = Math.Sqrt(number);
                    Console.WriteLine($"Результат: √{number} = {result}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Введите корректное число.");
            }
        }

        private void Modulus()
        {
            Console.WriteLine("Остаток от деления");
            try
            {
                Console.Write("Введите делимое: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите делитель: ");
                double b = Convert.ToDouble(Console.ReadLine());

                if (b == 0)
                {
                    Console.WriteLine("Ошибка! Деление на ноль невозможно.");
                }
                else
                {
                    double result = a % b;
                    Console.WriteLine($"Результат: {a} % {b} = {result}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Введите корректные числа.");
            }
        }

        private void QuadraticEquation()
        {
            Console.WriteLine("Решение квадратного уравнения");
            Console.WriteLine("Уравнение вида: ax² + bx + c = 0");

            try
            {
                Console.Write("Введите коэффициент a: ");
                double a = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите коэффициент b: ");
                double b = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите коэффициент c: ");
                double c = Convert.ToDouble(Console.ReadLine());

                if (a == 0)
                {
                    Console.WriteLine("Это не квадратное уравнение (a = 0)");
                    if (b != 0)
                    {
                        double x = -c / b;
                        Console.WriteLine($"Это линейное уравнение. Корень: x = {x}");
                    }
                    else
                    {
                        if (c == 0)
                            Console.WriteLine("Уравнение имеет бесконечно много решений");
                        else
                            Console.WriteLine("Уравнение не имеет решений");
                    }
                    return;
                }

      
                double discriminant = b * b - 4 * a * c;
                Console.WriteLine($"Дискриминант D = {discriminant}");

                if (discriminant > 0)
                {
                    double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                    Console.WriteLine("Уравнение имеет два различных вещественных корня:");
                    Console.WriteLine($"x₁ = {x1}");
                    Console.WriteLine($"x₂ = {x2}");
                }
                else if (discriminant == 0)
                {
                 
                    double x = -b / (2 * a);
                    Console.WriteLine("Уравнение имеет один вещественный корень:");
                    Console.WriteLine($"x = {x}");
                }
                else
                {

                    double realPart = -b / (2 * a);
                    double imaginaryPart = Math.Sqrt(-discriminant) / (2 * a);
                    Console.WriteLine("Уравнение имеет два комплексных корня:");
                    Console.WriteLine($"x₁ = {realPart} + {imaginaryPart}i");
                    Console.WriteLine($"x₂ = {realPart} - {imaginaryPart}i");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Введите корректные коэффициенты.");
            }
        }
    }
}