using System;
using System.Collections.Generic;
namespace Lab6
{
    /// <summary>
    /// Делегат, представляющий математическую операцию над двумя числами.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <returns>Результат операции.</returns>
    public delegate int MathOperation(int a, int b);
    /// <summary>
    /// Класс с реализацией математических методов и метода Calculate.
    /// </summary>
    public static class TaskOne
    {
        /// <summary>Складывает два числа.</summary>
        public static int Add(int a, int b) => a + b;

        /// <summary>Вычитает второе число из первого.</summary>
        public static int Subtract(int a, int b) => a - b;

        /// <summary>Умножает два числа.</summary>
        public static int Multiply(int a, int b) => a * b;

        /// <summary>
        /// Выполняет переданную через делегат операцию.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <param name="op">Делегат операции.</param>
        /// <returns>Результат.</returns>
        public static int Calculate(int a, int b, MathOperation op)
        {
            return op(a, b);
        }
    }
    /// <summary>
    /// Класс, содержащий расширяющие методы (Extension methods).
    /// </summary>
    public static class TaskTwoExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом (без использования встроенных методов Reverse).
        /// </summary>
        /// <param name="str">Проверяемая строка.</param>
        /// <returns>True, если строка палиндром.</returns>
        public static bool IsPalindrome(this string str)
        {
            if (string.IsNullOrEmpty(str)) return false;
            int left = 0;
            int right = str.Length - 1;

            while (left < right)
            {
                if (char.ToLower(str[left]) != char.ToLower(str[right])) return false;
                left++;
                right--;
            }
            return true;
        }
        /// <summary>
        /// Вычисляет сумму только четных чисел в списке.
        /// </summary>
        /// <param name="numbers">Список чисел.</param>
        /// <returns>Сумма четных чисел.</returns>
        public static int SumEven(this List<int> numbers)
        {
            int sum = 0; // Инициализация до цикла
            foreach (int num in numbers)
            {
                if (num % 2 == 0) sum += num;
            }
            return sum;
        }
    }
}