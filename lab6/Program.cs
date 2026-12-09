using System;
using System.Collections.Generic;
namespace Lab6
{
    /// <summary>
    /// Главный класс программы с меню.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nЛАБОРАТОРНАЯ РАБОТА №6");
                Console.WriteLine("1. Калькулятор");
                Console.WriteLine("2. Расширяющие методы");
                Console.WriteLine("3. Анонимные типы");
                Console.WriteLine("4. Коты");
                Console.WriteLine("5. Дроби");
                Console.WriteLine("0. Выход");
                string choice = Checked.ReadString("Выбор: ");

                switch (choice)
                {
                    case "1": RunTask1(); break;
                    case "2": RunTask2(); break;
                    case "3": TaskThree.Run(); break;
                    case "4": RunTask4(); break;
                    case "5": RunTask5(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        /// <summary>Выполнение задания 1.</summary>
        static void RunTask1()
        {
            Console.WriteLine("\nЗадание 1");
            int a = Checked.ReadInt("Первое число: ");
            int b = Checked.ReadInt("Второе число: ");

            MathOperation opAdd = TaskOne.Add;
            MathOperation opSub = TaskOne.Subtract;
            MathOperation opMul = TaskOne.Multiply;

            Console.WriteLine($"Сложение: {opAdd(a, b)}");
            Console.WriteLine($"Вычитание: {opSub(a, b)}");
            Console.WriteLine($"Умножение: {opMul(a, b)}");
            Console.WriteLine($"Calculate: {TaskOne.Calculate(a, b, opMul)}");
        }

        /// <summary>Выполнение задания 2.</summary>
        static void RunTask2()
        {
            Console.WriteLine("\nЗадание 2");
            string word = Checked.ReadString("Слово на палиндром: ");
            Console.WriteLine($"Палиндром? {word.IsPalindrome()}");

            string[] parts = Checked.ReadString("Числа через запятую: ").Split(',');
            List<int> numbers = new List<int>(); // Инициализация до цикла
            int parsedNum;

            for (int i = 0; i < parts.Length; i++)
            {
                if (int.TryParse(parts[i].Trim(), out parsedNum)) numbers.Add(parsedNum);
            }
            Console.WriteLine($"Сумма четных: {numbers.SumEven()}");
        }

        /// <summary>Выполнение задания 4.</summary>
        static void RunTask4()
        {
            Console.WriteLine("\nЗадание 4");
            string catName = Checked.ReadString("Введите имя кота: ");
            Cat barsik = new Cat(catName);

            barsik.meow();
            int times = Checked.ReadPositiveInt("Сколько раз еще мяукнуть? ");
            barsik.meow(times);

            List<IMeowable> meowables = new List<IMeowable>();
            meowables.Add(barsik);
            meowables.Add(new RobotCat());
            CatFuns.MeowsCare(meowables);

            Cat catForCount = new Cat("Счетный кот");
            CatProxy proxy = CatFuns.RunCaring(catForCount);
            Console.WriteLine($"Вывод: кот мяукал {proxy.MeowCounter} раз");
        }

        /// <summary>Выполнение задания 5.</summary>
        static void RunTask5()
        {
            Console.WriteLine("\nЗадание 5 (Дроби)");

            // Ввод первой дроби
            Console.WriteLine("Ввод f1:");
            int num1 = Checked.ReadInt("Числитель 1: ");
            int den1 = Checked.ReadPositiveInt("Знаменатель 1: ");
            Fraction f1 = new Fraction(num1, den1);

            // Ввод второй дроби
            Console.WriteLine("\nВвод f2:");
            int num2 = Checked.ReadInt("Числитель 2: ");
            int den2 = Checked.ReadPositiveInt("Знаменатель 2: ");
            Fraction f2 = new Fraction(num2, den2);

            // Ввод третьей дроби (для выражения)
            Console.WriteLine("\nВвод f3 (для выражения):");
            int num3 = Checked.ReadInt("Числитель 3: ");
            int den3 = Checked.ReadPositiveInt("Знаменатель 3: ");
            Fraction f3 = new Fraction(num3, den3);

            Console.WriteLine($"\nВаши дроби: f1 = {f1}, f2 = {f2}, f3 = {f3}");

            Console.WriteLine("\n5.1 Арифметические операции");
            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
            Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

            // Выражение (f1 + f2) / f3 - 5
            Console.WriteLine("\n Выражение (f1 + f2) / f3 - 5 ");
            int subtractNum = 5; // Жестко по заданию
            Fraction result = (f1 + f2) / f3 - subtractNum;
            Console.WriteLine($"({f1} + {f2}) / {f3} - {subtractNum} = {result}");

            Console.WriteLine("\n5.2 Сравнение дробей");
            Fraction f1_clone = new Fraction(f1.Numerator, f1.Denominator); // Создаем копию с теми же значениями
            Console.WriteLine($"f1 равно f1_clone по значению? {f1.Equals(f1_clone)}");
            Console.WriteLine($"f1 равно f2 по значению? {f1.Equals(f2)}");

            Console.WriteLine("\n 5.3 Клонирование дроби");
            Fraction clone = (Fraction)f1.Clone();
            Console.WriteLine($"Оригинал f1: {f1}");
            Console.WriteLine($"Клон f1: {clone}");
            Console.WriteLine($"Равны по значению? {f1.Equals(clone)}");

            Console.WriteLine("Изменяем числитель клона на 99...");
            clone.SetNumerator(99);
            Console.WriteLine($"Клон после изменения: {clone}");
            Console.WriteLine($"Оригинал f1 (должен остаться прежним): {f1}");

            Console.WriteLine("\n5.4 Кэширование (Декоратор)");
            IFraction cachedF1 = new CachedFraction(f1);
            Console.WriteLine($"Значение f1 в десятичном виде: {cachedF1.GetDecimalValue()}");

            int newNum = Checked.ReadInt("Введите новый числитель для f1: ");
            cachedF1.SetNumerator(newNum);
            Console.WriteLine($"После изменения: {cachedF1.GetDecimalValue()}");
        }
    }
}