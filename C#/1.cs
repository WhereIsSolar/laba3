using System;

class Program
{
    // Функция для вычисления углового коэффициента m
    static double CalculateM(double x1, double y1, double x2, double y2)
    {
        return (y2 - y1) / (x2 - x1);  // Формула для углового коэффициента
    }

    // Функция для вычисления свободного члена b
    static double CalculateB(double x, double y, double m)
    {
        return y - m * x;  // Формула для нахождения b
    }

    // Функция для вычисления значения прямой y = mx + b
    static double Line(double x, double m, double b)
    {
        return m * x + b;
    }

    // Функция для вычисления логарифма с защитой от неверных значений
    static double Logarithm(double x)
    {
        double arg = 2 + x;
        if (arg <= 0)
        {
            return double.NegativeInfinity;  // Если аргумент логарифма меньше или равен нулю, возвращаем -inf
        }
        return Math.Log(arg, 2);  // Используем Math.Log для вычисления логарифма по основанию 2
    }

    // Функция для вычисления верхней части окружности
    static double Circle(double x, double h, double k, double r)
    {
        double part = r * r - (x - h) * (x - h);  // (x - h)^2
        if (part < 0)
        {
            return double.NegativeInfinity;  // Если значение под корнем отрицательное, возвращаем -inf
        }
        return k + Math.Sqrt(part);  // Возвращаем верхнюю часть окружности
    }

    static void Main()
    {
        double xStart = -7.0, xEnd = 5.0, dx = 0.1;  // Шаг 0.1
        Console.WriteLine("  X\t f(X)");

        // Точки, через которые проходит прямая
        double x1 = -7.0, y1 = 1.0;
        double x2 = -6.0, y2 = -2.0;

        // Вычисление углового коэффициента и свободного члена для прямой
        double m = CalculateM(x1, y1, x2, y2);  // Угловой коэффициент
        double b = CalculateB(x1, y1, m);       // Свободный член

        // Параметры окружности для отрезка от -6 до -2
        double h1 = -4.0;  // Центр окружности по оси X
        double k1 = -2.0;  // Центр окружности по оси Y
        double r1 = 2.0;   // Радиус окружности

        // Параметры окружности для отрезка от 2 до 4 (центр в (3, 0), радиус 1)
        double h2 = 3.0;   // Центр окружности по оси X
        double k2 = 0.0;   // Центр окружности по оси Y
        double r2 = 1.0;   // Радиус окружности

        // Вычисление функции на отрезке от -7 до 5
        for (double x = xStart; x <= xEnd; x += dx)
        {
            double y = double.NaN;  // Инициализируем y значением NaN, чтобы избежать использования неинициализированной переменной

            // Для значений от -7 до -6 используем убывающую прямую
            if (x >= -7.0 && x <= -6.0)
            {
                y = Line(x, m, b);  // Используем прямую
            }
            // Для значений от -6 до -2 используем верхнюю часть окружности
            else if (x > -6.0 && x <= -2.0)
            {
                y = Circle(x, h1, k1, r1);  // Используем первую окружность
            }
            // Для значений от -2 до 2 используем логарифм
            else if (x > -2.0 && x <= 2.0)
            {
                y = Logarithm(x);  // Используем логарифм
            }
            // Для значений от 2 до 4 используем вторую окружность
            else if (x > 2.0 && x <= 4.0)
            {
                y = Circle(x, h2, k2, r2);  // Используем вторую окружность
            }
            // Для значений от 4 до 5 используем горизонтальную прямую: y = 0
            else if (x >= 4.0 && x <= 5.0)
            {
                y = 0.0;  // Прямая на оси Y
            }

            // Если значение функции оказалось -inf или NaN, выводим это
            if (double.IsNegativeInfinity(y))
            {
                Console.WriteLine($"{x:F2}\t -inf");
            }
            else if (double.IsNaN(y))
            {
                Console.WriteLine($"{x:F2}\t NaN");  // Выводим NaN, если не удалось вычислить значение
            }
            else
            {
                Console.WriteLine($"{x:F2}\t {y:F2}");  // Выводим значение функции с точностью до 2 знаков после запятой
            }
        }
    }
}
