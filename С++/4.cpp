#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

int main() {
    int n, m;
    cin >> n >> m;

    if (n < 0 || m < 0) {
        cout << "Ошибка: n и m не могут быть отрицательными." << endl;
        return 1;  
    }
    vector<int> a(n);
    for (int &x : a) cin >> x;

    // Массив dp, где dp[i] — это максимальный счёт игрока (начинает игру с позиции i)
    vector<long long> dp(n + 1, 0);

    long long total_sum = 0;
    for (int i = 0; i < n; ++i) {
        total_sum += a[i];
    }

    for (int i = n - 1; i >= 0; --i) {
        long long max_score = -100000000000000000, sum = 0;
        

        // возможное количество чисел, которое игрок может забрать за один ход
        for (int k = 1; k <= m && i + k <= n; ++k) {
            sum += a[i + k - 1];  

            // Игрок получает свою сумму + оставшиеся числа
            long long player_score = sum + total_sum - dp[i + k];

            max_score = max(max_score, player_score);
        }
        dp[i] = max_score;
    }
    if (dp[0] * 2 > total_sum)
        cout << 1 << '\n';  
    else
        cout << 0 << '\n';  
    return 0;
}
