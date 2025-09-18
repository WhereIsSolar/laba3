#include <iostream>
#include <vector>
#include <cmath>
#include <random>
#include <algorithm>
#include <iomanip>

using namespace std;

mt19937 mRand(random_device{}());

// Функция для генерации случайного целого числа в диапазоне [a, b]
int rand(int a, int b) {
    return uniform_int_distribution<int>(a, b)(mRand);
}

// Функция для генерации случайного вещественного числа в диапазоне [a, b]
double rd(double a, double b) {
    return uniform_real_distribution<double>(a, b)(mRand);
}

// Реализация решета Эратосфена для нахождения всех простых чисел до n
vector<int> eratosfen(int n) {
    vector<bool> isPrime(n+1, true);  // Изначально все числа считаем простыми
    isPrime[0] = isPrime[1] = false;  // 0 и 1 - не простые

    // Алгоритм решета: отмечаем составные числа, начиная с квадратов простых
    for(int i = 2; i * i <= n; i++) {
        if(isPrime[i]) {
            for(int j = i*i; j <= n; j += i) {
                isPrime[j] = false;
            }
        }
    }

    // Собираем все простые числа в вектор
    vector<int> primes;
    for(int i = 2; i <= n; i++) {
        if(isPrime[i]) {
            primes.push_back(i);
        }
    }
    return primes;
}

// Функция быстрого возведения в степень по модулю (a^b mod mod)
long powMod(long a, long b, int mod) {
    long res = 1;
    a %= mod;  // Применяем модуль сразу, чтобы избежать переполнения
    
    // Алгоритм быстрого возведения в степень
    while(b > 0) {
        if(b & 1)  // Если младший бит равен 1
            res = (res * a) % mod;  // Умножаем результат на текущее a
        
        a = (a * a) % mod;  // Возводим a в квадрат
        b >>= 1;  // Сдвигаем b вправо на 1 бит
    }
    return res;
}

// Генерация кандидата в простые числа для теста Миллера (n = 2m + 1)
pair<int, vector<int>> tables(vector<int>& primes, int b) {
    // Находим максимальный индекс простого числа, меньшего 2^(b-1)
    int maxInd = 0;
    while(maxInd < primes.size() && primes[maxInd] < (1 << (b - 1)))
        maxInd++;
    
    int m = 1;  // Произведение простых чисел
    vector<int> p;  // Вектор использованных простых множителей

    while(true) {
        // Выбираем случайное простое число и случайную степень
        int idx = rand(0, maxInd - 1);
        int pr = rand(1, b-1);
        
        // Вычисляем prime^power
        long tmp = 1;
        for(int i = 0; i < pr; i++)
            tmp *= primes[idx];
        
        // Проверяем на переполнение и умножаем
        if(tmp > 0 && m <= INT32_MAX / tmp) {
            m *= tmp;
            p.push_back(primes[idx]);
        }

        // Проверяем границы для m
        if(m > (1 << (b - 2))) {
            if(m >= (1 << (b - 1))) {
                // Если m слишком большое, начинаем заново
                m = 1;
                p.clear();
            } else {
                break;  // m в нужном диапазоне
            }
        }
    }
    return {2 * m + 1, p}; 
}

// Тест Миллера на простоту числа n с использованием множителей q и t тестов
bool TestAlgMiller(int n, vector<int> q, int t) {
    if (n < 2) return false;  // Числа меньше 2 не простые
    
    // Генерируем t случайных оснований для теста
    vector<int> a_val;
    for(int i = 0; i < min(t, n-3); i++) {
        a_val.push_back(rand(2, n-2));
    }

    // Проверяем малую теорему Ферма для всех оснований
    for(int a : a_val) {
        if(powMod(a, n-1, n) != 1) {
            return false;  // Число составное
        }
    }

    // Дополнительные проверки для каждого простого делителя q
    for(int g : q) {
        bool isPrime = false;
        for(int v : a_val) {
            if (powMod(v, (n-1) / g, n) != 1) {
                isPrime = true;
                break;
            }
        }
        if (!isPrime) {
            return false;  // Число составное
        }
    }
    return true;  // Число вероятно простое
}

// Тест Миллера-Рабина на простоту числа n с t тестами
bool ProbabilisticTest(int n, int t) {
    if(n < 2 || n % 2 == 0)
        return n == 2;  // Единственное простое четное число - 2

    // Представляем n-1 в виде d*2^s
    int d = n - 1;
    int s = 0;
    while (d % 2 == 0) {
        d /= 2;
        s++;
    }
    
    // Проводим t тестов
    for (int i = 0; i < t; ++i) {
        int a = rand(2, n - 2);
        long x = powMod(a, d, n);
    
        // Если x == 1 или x == n-1, переходим к следующему тесту
        if (x != 1 && x != n - 1) {
            bool isComposit = true;
            // Проверяем последовательность x^2, x^4... x^(2^(s-1)) mod n
            for (int r = 1; r < s; ++r) {
                x = powMod(x, 2, n);
                if (x == n - 1) {
                    isComposit = false;
                    break;
                }
            }
            if (isComposit)
                return false;  // Число составное
        }
    }
    return true;  // Число вероятно простое
}

// Генерация кандидата в простые числа для теста Поклингтона
pair<int, vector<int>> TestAlgPolington(const vector<int>& primes, int b) {
    // Находим максимальный индекс простого числа, меньшего 2^(b/2 + 1)
    int maxInd = 0;
    while (maxInd < primes.size() && primes[maxInd] < (1 << ((b / 2) + 1)))
        maxInd++;

    int m = 1;  // Произведение простых чисел
    vector<int> q;  // Вектор использованных простых множителей

    while (true) {
        // Выбираем случайное простое число и случайную степень
        int num = rand(0, maxInd - 1);
        int power = rand(1, (b / 2) + 1);
        long temp = pow(primes[num], power);

        // Проверяем на переполнение и умножаем
        if (temp > 0 && m <= INT32_MAX / temp) {
            m *= temp;
            q.push_back(primes[num]);
        }

        // Проверяем границы для m
        if (m > (1 << (b / 2))) {
            if (m >= (1 << ((b / 2) + 1))) {
                // Если m слишком большое, начинаем заново
                m = 1;
                q.clear();
            } else break;
        }
    }

    // Генерируем случайное нечетное R нужного размера
    int R;
    do {
        R = rand((1 << ((b / 2) - 1)) + 1, (1 << (b / 2)) - 1);
    } while (R % 2 != 0);

    return {R * m + 1, q};  // Возвращаем n = R*m + 1 и использованные простые множители
}

// Тест Поклингтона на простоту числа n с использованием множителей F и rounds тестов
bool finaltest(int n, const vector<int>& F, int rounds) {
    for (int i = 0; i < rounds; ++i) {
        int a = rand(2, n - 2);
        // Проверяем малую теорему Ферма
        if (powMod(a, n - 1, n) != 1)
            return false;  // Число составное

        bool passed = false;
        // Проверяем дополнительные условия для каждого делителя
        for (int q : F) {
            if (powMod(a, (n - 1) / q, n) == 1) {
                passed = true;
                break;
            }
        }
        if (!passed)
            return true;  // Число вероятно простое
    }
    return false;  // Не удалось подтвердить простоту
}

// Генерация простого числа по алгоритму ГОСТ 
int TestAlgGost(const vector<int>& primes, int b) {
    // Находим максимальный индекс простого числа, меньшего 2^(b/2)
    int maxInd = 0;
    while (maxInd < primes.size() && primes[maxInd] < (1 << (b / 2)))
        maxInd++;
        
    // Выбираем случайное простое число q
    int q = primes[rand(0, maxInd - 1)];

    while (true) {
        // Генерируем случайный параметр Э ∈ [0,1]
        double ep = rd(0, 1);
        // Вычисляем n по формуле
        double n_val = (pow(2, b-1)/q) + (pow(2, b - 1) * ep/q);
        int n = ceil(n_val);
        // Обеспечиваем четность n
        if (n % 2 != 0)
            n++;

        // Перебираем возможные значения u
        for (int u = 0; u < 1000; u += 2) {
            int p = (n + u) * q + 1;
            if (p > (1 << b)) {
                break;  // Превысили нужный размер
            }
            // Проверяем условия теоремы Диемитко
            if (powMod(2, p - 1, p) == 1 && powMod(2, n + u, p) != 1)
                return p;  // Нашли простое число
        }
    }
}

// Вычисление необходимого количества тестов для заданной вероятности ошибки
int calculateIterations(double errorProb) {
    int it = 0;
    double currProb = 1.0;
    // Каждая итерация теста уменьшает вероятность ошибки в 4 раза
    while(currProb > errorProb) {
        currProb /= 4.0;
        it++;
    }
    return it;
}


int main() {
    vector<int> prs = eratosfen(500);
    int b;
    cout << "Введите размер чисел в битах (7-31): ";
    cin >> b;

    if (b < 2 || b > 31) {
        cout << "Ошибка: некорректный размер!\n";
        return 1;
    }

    const double t_Error = 0.01;
    const int testIt = calculateIterations(t_Error);
    cout << "Используем " << testIt << " тестов для ошибки <= " << t_Error << endl;

    vector<tuple<int, char, int>> allNumbers;

    // Тест Миллера
    {
        int k = 0;
        while (allNumbers.size() < 10) {
            auto [n, q] = tables(prs, b);
            
            // Проверка на дубликаты
            bool duplicate = false;
            for (auto& num : allNumbers) {
                if (get<0>(num) == n) {
                    duplicate = true;
                    break;
                }
            }
            if (duplicate) continue;

            if (TestAlgMiller(n, q, testIt)) {
                allNumbers.emplace_back(n, '+', k);
                k = 0;
            } else {
                allNumbers.emplace_back(n, '-', k);
                k++;
            }
        }
    }

    // Тест Поклингтона
    {
        int k = 0;
        while (allNumbers.size() < 20) {
            auto [n, q] = TestAlgPolington(prs, b);
            
            bool duplicate = false;
            for (auto& num : allNumbers) {
                if (get<0>(num) == n) {
                    duplicate = true;
                    break;
                }
            }
            if (duplicate) continue;

            if (finaltest(n, q, testIt)) {
                allNumbers.emplace_back(n, '+', k);
                k = 0;
            } else {
                allNumbers.emplace_back(n, '-', k);
                k++;
            }
        }
    }

    // Тест ГОСТ
    {
        int k = 0;
        while (allNumbers.size() < 30) {
            int g = TestAlgGost(prs, b);
            
            bool duplicate = false;
            for (auto& num : allNumbers) {
                if (get<0>(num) == g) {
                    duplicate = true;
                    break;
                }
            }
            if (duplicate) continue;

            if (ProbabilisticTest(g, testIt)) {
                allNumbers.emplace_back(g, '+', k);
                k = 0;
            } else {
                allNumbers.emplace_back(g, '-', k);
                k++;
            }
        }
    }


    cout << "\nВсе проверенные числа:\n";
    cout << "   №     Число    Статус      k   Метод\n";
    for (size_t i = 0; i < allNumbers.size(); ++i) {
        string method;
        if (i < 10) method = "Миллер";
        else if (i < 20) method = "Поклингтон";
        else method = "ГОСТ";

        cout << " " << setw(3) << i + 1 << "  " 
             << setw(9) << get<0>(allNumbers[i]) << "     "
             << get<1>(allNumbers[i]) << "      "
             << setw(6) << get<2>(allNumbers[i]) << "  "
             << method << "\n";
    }

    return 0;
}
