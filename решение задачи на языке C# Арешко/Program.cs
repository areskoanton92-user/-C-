using System;

class Program
{
    static void Main()
    {
        // Инициализируем начальное значение
        int i = 10;

        // Цикл для перебора чисел от 10 до 20
        while (i <= 20)
        {
            // Выводим квадрат числа
            Console.WriteLine($"Квадрат числа {i} равен {i * i}");

            // Увеличиваем значение на 1
            i++;
        }

        Console.ReadKey(); // Ждем нажатия клавиши
    }
}
