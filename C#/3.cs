using System;

class Program
{
    // Функция для вычисления НОД (наибольший общий делитель) двух чисел a и b
    static int Gcd(int a, int b)
    {
        // Используем рекурсивный алгоритм Евклида для вычисления НОД
        return b == 0 ? a : Gcd(b, a % b);  // если b == 0, то НОД — это a
    }

    // Функция для вычисления суммы ряда
    static string CalculateSeries(int a, int b)
    {
        // Проверка на расходимость ряда, если b == 1, то ряд расходится
        if (b == 1)
        {
            return "infinity";  // Ряд расходится, возвращаем строку "infinity"
        }

        // Для случая, когда a == 1
        if (a == 1)
        {
            // Числитель для этого случая: b
            int numerator = b;
            // Знаменатель для этого случая: (b - 1)^2
            int denominator = (b - 1) * (b - 1);
            // Находим наибольший общий делитель числителя и знаменателя
            int commonDivisor = Gcd(numerator, denominator);
            // Возвращаем строку в виде дроби, сокращённой на НОД
            return $"{numerator / commonDivisor}/{denominator / commonDivisor}";
        }
        // Для случая, когда a == 2
        else if (a == 2)
        {
            // Числитель для этого случая: b * (b + 1)
            int numerator = b * (b + 1);
            // Знаменатель для этого случая: (b - 1)^3
            int denominator = (b - 1) * (b - 1) * (b - 1);
            // Находим наибольший общий делитель числителя и знаменателя
            int commonDivisor = Gcd(numerator, denominator);
            // Возвращаем строку в виде дроби, сокращённой на НОД
            return $"{numerator / commonDivisor}/{denominator / commonDivisor}";
        }
        else
        {
            // Для других значений a (3-10), ряд считается иррациональным
            return "irrational";  // Ряд не вычисляется, возвращаем строку "irrational"
        }
    }

    static void Main()
    {
        int a, b;
        // Вводим два числа a и b
        string input = Console.ReadLine();
        string[] parts = input.Split();
        a = int.Parse(parts[0]);
        b = int.Parse(parts[1]);

        // Проверка на корректность входных значений
        // Если a или b выходят за пределы от 1 до 10, выводим ошибку
        if (a < 1 || a > 10 || b < 1 || b > 10)
        {
            Console.WriteLine("invalid input");  // Если вход некорректный, выводим сообщение об ошибке
            return;  // Завершаем программу
        }

        // Выводим результат вычисления ряда
        Console.WriteLine(CalculateSeries(a, b));  // Вызываем функцию для вычисления ряда и выводим результат
    }
}
