using System;
using System.Collections.Generic;
using System.Linq;

class PrimeNumberGeneration
{
    static Random random = new Random(); // Создаем объект для генерации случайных чисел

    // 1. Построение таблицы простых чисел с помощью решета Эратосфена
    static void EratosthenesSieve(ref List<int> primes)
    {
        for (int i = 2; i <= 500; i++) 
        {
            primes.Add(i);  // Добавляем числа от 2 до 500 в список простых чисел
        }

        for (int i = 0; i <= Math.Sqrt(primes.Count); i++) 
        {
            int j = i + 1;
            while (j < primes.Count) 
            {
                if (primes[j] % primes[i] == 0) 
                {
                    primes.RemoveAt(j); // Удаляем составные числа, которые делятся на текущие простые числа
                } 
                else 
                {
                    j++; // Переходим к следующему числу
                }
            }
        }
    }

    // Генерация случайного числа в заданном диапазоне
    static int GetRandomNumber(int min, int max)
    {
        return random.Next(min, max + 1);  // Генерируем случайное число от min до max
    }

    // Быстрое возведение числа в степень по модулю
    static int ModPow(int a, int q, int n)
    {
        int result = 1; 
        a = a % n;  // Приводим число к модулю n
        while (q > 0)
        {
            if (q % 2 == 1) 
                result = (result * a) % n;  // Если степень нечётная, умножаем результат на a
            a = (a * a) % n;  // Возводим a в квадрат по модулю n
            q /= 2;  // Делим степень пополам
        }
        return result;  // Возвращаем результат
    }

    // Каноническое разложение числа n
    static int FactorizeCanonical(int n, List<int> qi)
    {
        var factors = new Dictionary<int, int>(); // Словарь для хранения простых делителей числа и их степеней

        for (int i = 2; i * i <= n; i++)  // Проходим по числам до квадратного корня из n
        {
            while (n % i == 0)  // Пока число делится на i
            {
                if (!factors.ContainsKey(i)) factors[i] = 0; // Если i еще нет в словаре, добавляем его
                factors[i]++;  // Увеличиваем степень делителя
                n /= i;  // Делим число на i
                qi.Add(i);  // Добавляем делитель в список
            }
        }
        if (n > 1) 
        {
            factors[n] = 1;  // Если n осталось простым, добавляем его в словарь
        }

        int m = 1;
        foreach (var factor in factors) 
        {
            m *= (int)Math.Pow(factor.Key, factor.Value); // Возводим каждый делитель в степень и умножаем на m
        }

        return m / 2; // Возвращаем результат, делённый на 2
    }

    // Функция Эйлера для числа n
    static int Phi(int n)
    {
        int result = n;
        for (int p = 2; p * p <= n; ++p)  // Проходим по числам до квадратного корня из n
        {
            if (n % p == 0) 
            {
                while (n % p == 0)
                {
                    n /= p;  // Делим n на p
                }
                result -= result / p;  // Вычитаем из результата часть, которая делится на p
            }
        }
        if (n > 1) 
        {
            result -= result / n;  // Если n простое, вычитаем ещё раз
        }
        return result;  // Возвращаем результат
    }

    // Тест Миллера для проверки, является ли число простым
    static bool TestMiller(int n, int t, List<int> qi)
    {
        if (n == 2) return true;  // 2 — простое число
        if (n < 2 || n % 2 == 0) return false;  // Числа меньше 2 или чётные не простые

        int n_minus_1 = n - 1; 
        int m = FactorizeCanonical(n_minus_1, qi);  // Разлагаем n-1 на каноническое разложение

        if (n_minus_1 == 2 * m) 
        {
            foreach (var j in qi) 
            {
                for (int i = 0; i < t; i++)  // Выполняем t итераций теста
                {
                    int a = GetRandomNumber(2, n - 1);  // Генерируем случайное число

                    if (ModPow(a, n_minus_1, n) == 1) 
                    {
                    }
                    else
                    {
                        return false;  // Если тест не пройден, число составное
                    }

                    int q_part = n_minus_1 / j;  // Разделяем степень n-1 на простые множители
                    int result1 = ModPow(a, q_part, n);  // Проверяем второе условие теста
                    if (result1 != 1) break;  // Если результат не равен 1, число составное
                }
            }
        }
        return true;  // Число вероятно простое
    }

    // НОД
    static int NOD(int a, int b)
    {
        if (b == 0) return a;  // Если b равно 0, возвращаем a
        return NOD(b, a % b);  // Рекурсивно находим НОД
    }

    // Тест Поклингтона для проверки простоты
    static bool TestPoklingtona(int n, int t, List<int> qi, int F, int R)
    {
        if (n == 2 || n == 5) return true;  // 2 и 5 — простые числа
        if (n < 2 || n % 2 == 0) return false;  // Числа меньше 2 или чётные — не простые

        bool proverka = false;
        for (int j = 0; j < t; j++) 
        {
            int a = GetRandomNumber(2, n - 1);  // Генерация случайного числа

            if (ModPow(a, n - 1, n) != 1) 
            {
                return false;  // Если a^(n-1) ≡ 1 по модулю n, то продолжаем
            }

            foreach (int q in qi)  // Для каждого простого делителя из разложения n-1
            {
                if (ModPow(a, (n - 1) / q, n) == 1) 
                {
                    proverka = false;  // Если выполняется условие, число составное
                    break;
                }
                else 
                {
                    proverka = true;  // Если не выполняется, число простое
                }
            }

            if (proverka == true) return true;  // Число простое
        }
        return false;  // Число составное
    }

    // ГОСТ Р 34.10-94
    static bool GOST(int t, int q1, ref int p)
    {
        p = 0;
        while (true)
        {
            int N1 = (int)Math.Ceiling(Math.Pow(2, t - 1) / q1);  // Вычисляем N1
            int N2 = (int)Math.Ceiling(Math.Pow(2, t - 1) * 0 / q1);  // Вычисляем N2

            double N = N1 + N2;  // Суммируем N1 и N2
            int roundedN = (int)Math.Round(N);  // Округляем N
            if (roundedN % 2 != 0)  // Если N нечётное
            {
                roundedN++;  // Увеличиваем N на 1, чтобы оно стало чётным
            }

            for (int u = 0; Math.Pow(2, t) >= (roundedN + u) * q1 + 1; u += 2)  // Ищем число, соответствующее критериям
            {
                p = (roundedN + u) * q1 + 1;  // Вычисляем p
                if (ModPow(2, p - 1, p) == 1 && ModPow(2, roundedN + u, p) != 1)  // Проверка условия простоты
                {
                    return true;  // Если условие выполнено, p — простое число
                }
            }
        }
    }

    // Тест вероятности для проверки числа
    static bool TestVeroyatnost(int n, int t, int R, int F)
    {
        if (NOD(R, F) == 1)
        {
            double VerMiller = (double)Phi(n - 1) / (n - 1) * t;  // Вероятность по Миллеру
            double VerPoglint = (double)Phi(n) / n * t;  // Вероятность по Поклингтону
            double result = 1 - VerMiller - VerPoglint;  // Итоговая вероятность
            return (result <= 0.1);  // Если вероятность ошибки меньше 10%, то число простое
        }
        else
        {
            double VerMiller = (double)Phi(n - 1) / n * t;  // Вероятность по Миллеру
            double result = 1 - VerMiller;
            return (result <= 0.1);  // Если вероятность ошибки меньше 10%, то число простое
        }
    }

    // Вывод результата
    static void InPut(int n, bool testResult, int k)
    {
        if (testResult && k <= 5)  // Если число прошло тест и отклонённых чисел меньше 5
        {
            Console.WriteLine($"{n}\t\t+\t\t{k}");  // Выводим число, символ "+" и количество отклонений
        }
        else
        {
            Console.WriteLine($"{n}\t\t-\t\t{k}");  // Иначе выводим символ "-"
        }
    }

    // Основной метод
    static void Main()
    {
        List<int> Prost500 = new List<int>();
        EratosthenesSieve(ref Prost500);  // Заполняем список простыми числами до 500

        int t1 = 5;  // Количество итераций для теста Миллера
        int k = 0;   // Счётчик отклонённых чисел
        int p = 0;   // Будет использована для хранения четного числа
        int t = 7;   // Количество итераций для тестов простоты
        int q1 = 13;  // Пример параметра для теста ГОСТ

        Console.WriteLine("Number|\tProbabilistic test|\tCount rejected numbers");
        Console.WriteLine("-------------------------------------------------------");

        for (int i = 0; i < 10; i++)  // Цикл для генерации 10 чисел
        {
            List<int> qi = new List<int>();
            int F = 1;
            int n = GetRandomNumber(2, 500 - 1);  // Генерация случайного числа
            int nMinus1 = n - 1;
            int R = 1;

            F = FactorizeCanonical(nMinus1, qi);  // Каноническое разложение n-1

            bool millerResult = TestMiller(n, t1, qi);  // Результат теста Миллера
            bool poklingtonResult = TestPoklingtona(n, t1, qi, R, F);  // Результат теста Поклингтона

            if (!millerResult || !poklingtonResult)  // Если одно из тестов не пройдено
            {
                k++;
                i--;  // Повторяем тест
                continue;
            }
            bool gostResult = GOST(t, q1, ref p);  // Результат теста ГОСТ

            bool veroyatnostResult = TestVeroyatnost(n, t1, R, F);  // Результат теста вероятности
            InPut(n, veroyatnostResult, k);  // Выводим результат

            if (millerResult && poklingtonResult)
            {
                k = 0;  // Сбрасываем счётчик отклонённых чисел
            }
        }
    }
}
