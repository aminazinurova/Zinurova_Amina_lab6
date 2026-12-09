using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Интерфейс мяукающих.
    /// </summary>
    public interface IMeowable
    {
        /// <summary>Издает звук мяуканья.</summary>
        void meow();
    }

    /// <summary>
    /// Класс Кот (без счетчиков).
    /// </summary>
    public class Cat : IMeowable
    {
        private string _name;

        /// <summary>Создает кота.</summary>
        public Cat(string name) { _name = name; }

        /// <summary>Мяукает один раз.</summary>
        public void meow() { Console.WriteLine($"{_name}: мяу!"); }

        /// <summary>Мяукает N раз.</summary>
        public void meow(int times)
        {
            if (times <= 0) return;
            Console.Write($"{_name}: мяу");
            for (int i = 1; i < times; i++) Console.Write("-мяу");
            Console.WriteLine("!");
        }

        /// <summary>Текстовое представление.</summary>
        public override string ToString() => $"кот: {_name}";
    }

    /// <summary>
    /// Произвольный мяукающий класс.
    /// </summary>
    public class RobotCat : IMeowable
    {
        public void meow() { Console.WriteLine("Робокот: мяу!"); }
    }

    /// <summary>
    /// Прокси-класс, который считает мяуканья, не меняя класс Cat.
    /// </summary>
    public class CatProxy : IMeowable
    {
        private Cat _realCat;
        /// <summary>Счетчик мяуканий.</summary>
        public int MeowCounter { get; private set; }

        /// <summary>Создает прокси.</summary>
        public CatProxy(Cat realCat)
        {
            _realCat = realCat;
            MeowCounter = 0;
        }

        /// <summary>Перехватывает вызов и считает его.</summary>
        public void meow()
        {
            _realCat.meow();
            MeowCounter++;
        }
    }

    /// <summary>
    /// Вспомогательные методы для работы с мяукающими.
    /// </summary>
    public static class CatFuns
    {
        /// <summary>Заставляет мяукать всех в коллекции.</summary>
        public static void MeowsCare(List<IMeowable> meowables)
        {
            foreach (var m in meowables) m.meow();
        }

        /// <summary>Заставляет кота мяукнуть 5 раз и возвращает Прокси.</summary>
        public static CatProxy RunCaring(Cat cat)
        {
            CatProxy proxy = new CatProxy(cat);
            for (int i = 0; i < 5; i++) proxy.meow();
            return proxy;
        }
    }
}