using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

// по зд: Базовый класс равнобедренный треугольник
public class IsoscelesTriangle
{
    // по зд: Поля становятся protected
    protected double baseLength;    // Длина основания
    protected double vertexAngle;   // Угол при вершине в градусах

    // по зд: Конструктор с параметрами
    public IsoscelesTriangle(double baseVal = 0, double angle = 0)
    {
        Init(baseVal, angle);
    }

    // по зд: Метод инициализации всех полей
    public virtual void Init(double baseVal, double angle)
    {
        // по зд: Защита от некорректных данных
        if (baseVal <= 0)
            throw new ArgumentException("Длина основания должна быть положительной");

        if (angle <= 0 || angle >= 180)
            throw new ArgumentException("Угол должен быть в диапазоне (0, 180)");

        this.baseLength = baseVal;
        this.vertexAngle = angle;
    }

    // по зд: Виртуальный метод вывода на экран
    public virtual void Display()
    {
        Console.WriteLine($"Равнобедренный треугольник:");
        Console.WriteLine($"  Основание: {baseLength:F2}");
        Console.WriteLine($"  Угол при вершине: {vertexAngle:F2}°");
        Console.WriteLine($"  Периметр: {CalculatePerimeter():F2}");
    }

    // по зд: Метод вычисления периметра
    public virtual double CalculatePerimeter()
    {
        // по зд: Вычисляем боковые стороны через основание и угол
        double radianAngle = Math.PI * vertexAngle / 360; // угол между основанием и боковой стороной
        double sideLength = (baseLength / 2) / Math.Cos(radianAngle);
        return baseLength + 2 * sideLength;
    }

    // по зд: Геттеры для доступа к полям
    public double GetBaseLength() { return baseLength; }
    public double GetVertexAngle() { return vertexAngle; }
}

// по зд: Производный класс треугольников на плоскости X0Y на расстоянии z
public class TriangleIn3D : IsoscelesTriangle
{
    // по зд: Новое поле private
    private double z;

    // по зд: Конструктор по умолчанию
    public TriangleIn3D() : base() // вызов конструктора базового класса
    {
        this.z = 0;
    }

    // по зд: Конструктор с параметрами - вызов конструктора базового класса
    public TriangleIn3D(double baseVal, double angle, double z) : base(baseVal, angle)
    {
        this.z = z;
    }

    // по зд: Методы Get, Put для работы с полем z
    public double GetZ()
    {
        return z;
    }

    public void SetZ(double z)
    {
        this.z = z;
    }

    // по зд: Перегрузка метода CalculatePerimeter с учетом нового поля
    public override double CalculatePerimeter()
    {
        // по зд: "Периметр" такого треугольника – периметр треугольника на X0Y плюс z
        return base.CalculatePerimeter() + this.z; // вызов базового метода через 'base'
    }

    // по зд: Перегрузка функции Display для производного класса с вызовом функции базового класса
    public override void Display()
    {
        Console.WriteLine($"Треугольник в 3D (на плоскости Z={z:F2}):");
        base.Display(); // вызов функции базового класса
        Console.WriteLine($"  Расстояние до плоскости XY: {z:F2}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // по зд: Установка русской локализации
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
        CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Random random = new Random();

        // по зд: Создание коллекции List из объектов базового и производного классов
        List<IsoscelesTriangle> container = new List<IsoscelesTriangle>();

        // по зд: Заполнение контейнера 15 объектами в случайном порядке со случайными значениями
        for (int i = 0; i < 15; i++)
        {
            int type = random.Next(0, 2); // 0 - базовый, 1 - производный
            double baseVal = 1.0 + (10.0 - 1.0) * random.NextDouble(); // Случайное основание [1, 10]
            double angle = 10.0 + (170.0 - 10.0) * random.NextDouble(); // Случайный угол [10, 170]
            double z = 0.0 + (5.0 - 0.0) * random.NextDouble(); // Случайное z [0, 5]

            if (type == 0)
            {
                container.Add(new IsoscelesTriangle(baseVal, angle));
            }
            else
            {
                container.Add(new TriangleIn3D(baseVal, angle, z));
            }
        }

        // по зд: Вывод содержимого контейнера в цикле через Display()
        Console.WriteLine("=== Содержимое контейнера ===");
        foreach (var obj in container)
        {
            obj.Display();
            Console.WriteLine();
        }

        // по зд: Вычисление числа объектов базового и производного классов
        int baseCount = container.Count(obj => obj is IsoscelesTriangle && !(obj is TriangleIn3D));
        int derivedCount = container.Count(obj => obj is TriangleIn3D);
        double sumPerimeter = container.Sum(obj => obj.CalculatePerimeter());

        // по зд: Вывод результатов подсчета
        Console.WriteLine($"Число объектов базового класса: {baseCount}");
        Console.WriteLine($"Число объектов производного класса: {derivedCount}");
        Console.WriteLine($"Сумма периметров всех объектов: {sumPerimeter:F2}");
    }
}