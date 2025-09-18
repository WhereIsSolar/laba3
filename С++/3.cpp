#include <iostream>
#include <vector>
#include <cstdint>
using namespace std;

uint64_t nod(uint64_t x, uint64_t y){     // Функция для вычисления НОД 
    while (y != 0){
        uint64_t temp = y;
        y = x % y;
        x = temp;
    }
    return x;
}

int main(){
    int a, b;
    cin >> a >> b;
    if (b == 1){        // Если b == 1, ряд расходится
        cout << "infinity" << endl;
        return 0;
    } 
    if (a > 10 || a < 1 || b > 10 || b < 1){
        cout << "Вышли за интервал" << endl;
        return 0;
    }
    vector<vector<uint64_t>> S2(11, vector<uint64_t>(11, 0));     // Предвычисление чисел Стирлинга второго рода для a от 0 до 10
    S2[0][0] = 1;
    for (int n = 1; n <= 10; n++){
        for (int k = 1; k <= n; k++){
            S2[n][k] = k * S2[n-1][k] + S2[n-1][k-1];
        }
    }
    vector<uint64_t> fact(11, 1);           // Предвычисление факториалов для k от 0 до 10
    for (int i = 1; i <= 10; i++){
        fact[i] = fact[i-1] * i;
    }
    uint64_t denom = 1;     // Вычисление знаменателя вида: (b-1)^(a+1)
    for (int i = 0; i < a + 1; i++){
        denom *= (b - 1);
    }
    uint64_t numer = 0;     // Вычисление числителя: b * sum_{k=1}^{a} [ S2(a,k) * fact[k] * (b-1)^(a-k) ]
    for (int k = 1; k <= a; k++){
        uint64_t power = 1;
        for (int i = 0; i < a - k; i++) power *= (b - 1);
        numer += S2[a][k] * fact[k] * power;
    }
    numer *= b;
    uint64_t g = nod(numer, denom);     // Сокращение дроби
    numer /= g;
    denom /= g;
    cout << "Сумма ряда: " <<numer << '/' << denom << endl;
    return 0;
}
