using System;

namespace Lab6
{
    /// <summary>
    /// Класс Книга.
    /// </summary>
    public class Book
    {
        /// <summary>Название.</summary>
        public string Title { get; set; }
        /// <summary>Автор.</summary>
        public string Author { get; set; }
        /// <summary>Год издания.</summary>
        public int Year { get; set; }

        /// <summary>Создает книгу.</summary>
        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }
    }

    /// <summary>
    /// Логика для 3-го задания (Анонимные типы).
    /// </summary>
    public static class TaskThree
    {
        /// <summary>
        /// Запускает выполнение задания 3.
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n 3.1: Анонимный тип");
            string title = Checked.ReadString("Введите название книги: ");
            string author = Checked.ReadString("Введите автора книги: ");
            int year = Checked.ReadInt("Введите год издания: ");

            Book book = new Book(title, author, year);

            var shortInfo = new { book.Title, book.Author };
            Console.WriteLine($"Анонимный тип: {shortInfo.Title}, {shortInfo.Author}");

            Console.WriteLine("\n3.2: Массив анонимных типов");
            Random rnd = new Random();

            var points = new[]
            {
                new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) },
                new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) },
                new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) },
                new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) },
                new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) }
            };

            foreach (var point in points)
            {
                Console.WriteLine($"X = {point.X}, Y = {point.Y}");
            }
        }
    }
}