using System;
namespace Lab6
{
    /// <summary>
    /// Интерфейс, описывающий поведение математической дроби.
    /// Наследует интерфейс ICloneable для поддержки клонирования.
    /// </summary>
    public interface IFraction : ICloneable
    {
        /// <summary>
        /// Возвращает числитель дроби.
        /// </summary>
        int Numerator { get; }

        /// <summary>
        /// Возвращает знаменатель дроби.
        /// </summary>
        int Denominator { get; }

        /// <summary>
        /// Возвращает вещественное значение дроби (результат деления числителя на знаменатель).
        /// </summary>
        /// <returns>Вещественное число.</returns>
        double GetDecimalValue();

        /// <summary>
        /// Устанавливает новый числитель дроби.
        /// </summary>
        /// <param name="num">Новый числитель.</param>
        void SetNumerator(int num);

        /// <summary>
        /// Устанавливает новый знаменатель дроби.
        /// </summary>
        /// <param name="den">Новый знаменатель. Не может быть равен нулю.</param>
        void SetDenominator(int den);
    }

    /// <summary>
    /// Класс, реализующий математическую дробь.
    /// </summary>
    public class Fraction : IFraction
    {
        private int _numerator;
        private int _denominator;

        /// <summary>
        /// Возвращает числитель.
        /// </summary>
        public int Numerator => _numerator;

        /// <summary>
        /// Возвращает знаменатель.
        /// </summary>
        public int Denominator => _denominator;

        /// <summary>
        /// Создает экземпляр дроби.
        /// </summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель (не может быть равен нулю).</param>
        /// <exception cref="DivideByZeroException">Выбрасывается, если знаменатель равен нулю.</exception>
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменатель не может быть 0!");
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
            _numerator = numerator;
            _denominator = denominator;
        }

        /// <summary>
        /// Устанавливает новый числитель.
        /// </summary>
        /// <param name="num">Новый числитель.</param>
        public void SetNumerator(int num) => _numerator = num;

        /// <summary>
        /// Устанавливает новый знаменатель.
        /// </summary>
        /// <param name="den">Новый знаменатель.</param>
        /// <exception cref="DivideByZeroException">Выбрасывается, если знаменатель равен нулю.</exception>
        public void SetDenominator(int den)
        {
            if (den == 0)
                throw new DivideByZeroException("Знаменатель не может быть 0!");
            _denominator = den < 0 ? -den : den;
            if (den < 0) _numerator = -_numerator;
        }

        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        /// <returns>Результат деления числителя на знаменатель.</returns>
        public double GetDecimalValue() => (double)_numerator / _denominator;

        /// <summary>
        /// Возвращает строковое представление дроби в формате "числитель/знаменатель".
        /// </summary>
        /// <returns>Строка с дробью.</returns>
        public override string ToString() => $"{_numerator}/{_denominator}";

        /// <summary>
        /// Складывает две дроби.
        /// </summary>
        /// <param name="a">Первая дробь.</param>
        /// <param name="b">Вторая дробь.</param>
        /// <returns>Новая дробь — результат сложения.</returns>
        public static Fraction operator +(Fraction a, Fraction b) =>
            new Fraction(
                a._numerator * b._denominator + b._numerator * a._denominator,
                a._denominator * b._denominator);

        /// <summary>
        /// Складывает дробь с целым числом.
        /// </summary>
        /// <param name="a">Дробь.</param>
        /// <param name="b">Целое число.</param>
        /// <returns>Новая дробь — результат сложения.</returns>
        public static Fraction operator +(Fraction a, int b) => a + new Fraction(b, 1);

        /// <summary>
        /// Вычитает одну дробь из другой.
        /// </summary>
        /// <param name="a">Уменьшаемая дробь.</param>
        /// <param name="b">Вычитаемая дробь.</param>
        /// <returns>Новая дробь — результат вычитания.</returns>
        public static Fraction operator -(Fraction a, Fraction b) =>
            new Fraction(
                a._numerator * b._denominator - b._numerator * a._denominator,
                a._denominator * b._denominator);

        /// <summary>
        /// Вычитает целое число из дроби.
        /// </summary>
        /// <param name="a">Дробь.</param>
        /// <param name="b">Целое число.</param>
        /// <returns>Новая дробь — результат вычитания.</returns>
        public static Fraction operator -(Fraction a, int b) => a - new Fraction(b, 1);

        /// <summary>
        /// Умножает две дроби.
        /// </summary>
        /// <param name="a">Первая дробь.</param>
        /// <param name="b">Вторая дробь.</param>
        /// <returns>Новая дробь — результат умножения.</returns>
        public static Fraction operator *(Fraction a, Fraction b) =>
            new Fraction(a._numerator * b._numerator, a._denominator * b._denominator);

        /// <summary>
        /// Умножает дробь на целое число.
        /// </summary>
        /// <param name="a">Дробь.</param>
        /// <param name="b">Целое число.</param>
        /// <returns>Новая дробь — результат умножения.</returns>
        public static Fraction operator *(Fraction a, int b) =>
            new Fraction(a._numerator * b, a._denominator);

        /// <summary>
        /// Делит одну дробь на другую.
        /// </summary>
        /// <param name="a">Делимое.</param>
        /// <param name="b">Делитель.</param>
        /// <returns>Новая дробь — результат деления.</returns>
        /// <exception cref="DivideByZeroException">Выбрасывается, если числитель делителя равен нулю.</exception>
        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b._numerator == 0)
                throw new DivideByZeroException("Деление на ноль!");
            return new Fraction(a._numerator * b._denominator, a._denominator * b._numerator);
        }

        /// <summary>
        /// Делит дробь на целое число.
        /// </summary>
        /// <param name="a">Дробь.</param>
        /// <param name="b">Целое число.</param>
        /// <returns>Новая дробь — результат деления.</returns>
        /// <exception cref="DivideByZeroException">Выбрасывается, если число равно нулю.</exception>
        public static Fraction operator /(Fraction a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль!");
            return new Fraction(a._numerator, a._denominator * b);
        }

        /// <summary>
        /// Сравнивает две дроби по их числителю и знаменателю.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>True, если дроби равны.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
                return this._numerator == other._numerator && this._denominator == other._denominator;
            return false;
        }

        /// <summary>
        /// Возвращает хэш-код дроби.
        /// </summary>
        /// <returns>Хэш-код.</returns>
        public override int GetHashCode() => HashCode.Combine(_numerator, _denominator);

        /// <summary>
        /// Создает копию дроби.
        /// </summary>
        /// <returns>Новый объект дроби с такими же значениями.</returns>
        public object Clone() => new Fraction(_numerator, _denominator);
    }

    /// <summary>
    /// Декоратор для кэширования вещественного значения дроби.
    /// Реализует паттерн "Декоратор".
    /// </summary>
    public class CachedFraction : IFraction
    {
        private IFraction _innerFraction;
        private double? _cachedValue;

        /// <summary>
        /// Создает декоратор для указанной дроби.
        /// </summary>
        /// <param name="fraction">Дробь, которую нужно обернуть.</param>
        public CachedFraction(IFraction fraction)
        {
            _innerFraction = fraction;
            _cachedValue = null;
        }

        /// <summary>Возвращает числитель оборачиваемой дроби.</summary>
        public int Numerator => _innerFraction.Numerator;

        /// <summary>Возвращает знаменатель оборачиваемой дроби.</summary>
        public int Denominator => _innerFraction.Denominator;

        /// <summary>
        /// Устанавливает числитель и сбрасывает кэш.
        /// </summary>
        /// <param name="num">Новый числитель.</param>
        public void SetNumerator(int num)
        {
            _innerFraction.SetNumerator(num);
            _cachedValue = null;
        }

        /// <summary>
        /// Устанавливает знаменатель и сбрасывает кэш.
        /// </summary>
        /// <param name="den">Новый знаменатель.</param>
        public void SetDenominator(int den)
        {
            _innerFraction.SetDenominator(den);
            _cachedValue = null;
        }

        /// <summary>
        /// Возвращает вещественное значение дроби. Использует кэш, если значение уже вычислялось.
        /// </summary>
        /// <returns>Вещественное значение дроби.</returns>
        public double GetDecimalValue()
        {
            if (!_cachedValue.HasValue)
                _cachedValue = _innerFraction.GetDecimalValue();
            return _cachedValue.Value;
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        /// <returns>Строка вида "числитель/знаменатель".</returns>
        public override string ToString() => _innerFraction.ToString();

        /// <summary>
        /// Создает копию декоратора с копией внутренней дроби.
        /// </summary>
        /// <returns>Новый объект CachedFraction.</returns>
        public object Clone() => new CachedFraction((IFraction)_innerFraction.Clone());
    }
}