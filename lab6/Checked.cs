using System;

namespace Lab6
{
    /// <summary>
    /// Вспомогательный класс для безопасного ввода данных с клавиатуры.
    /// </summary>
    internal class Checked
    {
        /// <summary>
        /// Запрашивает у пользователя целое число до тех пор, пока не будет введено корректное значение.
        /// </summary>
        /// <param name="prompt">Текст приглашения к вводу.</param>
        /// <returns>Введенное целое число.</returns>
        public static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int x)) return x;
                Console.Write("Ошибка. Введите целое число: ");
            }
        }

        /// <summary>
        /// Запрашивает положительное целое число (например, для знаменателя дроби или ID).
        /// </summary>
        /// <param name="prompt">Текст приглашения.</param>
        /// <returns>Положительное целое число.</returns>
        public static int ReadPositiveInt(string prompt)
        {
            Console.Write(prompt);
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int x) && x > 0) return x;
                Console.Write("Ошибка. Введите положительное число: ");
            }
        }

        /// <summary>
        /// Запрашивает непустую строку (обрезает пробелы по краям).
        /// </summary>
        /// <param name="prompt">Текст приглашения.</param>
        /// <returns>Введенная строка.</returns>
        public static string ReadString(string prompt)
        {
            Console.Write(prompt);
            while (true)
            {
                string input = Console.ReadLine();
                if (input != null && input.Trim() != "") return input.Trim();
                Console.Write("Ошибка. Строка не может быть пустой: ");
            }
        }
    }
}