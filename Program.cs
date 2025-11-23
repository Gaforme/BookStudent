using System;

public struct Book
{
    public string Title { get; set; }
    public string Author { get; set; }
}

public class Student
{
    // Статический счетчик для подсчета созданных объектов Student
    private static int _studentCount = 0;

    // Свойства для хранения информации о студенте и его любимой книге
    public string Name { get; set; }
    public Book FavoriteBook { get; set; }

    // Конструктор класса Student
    public Student(string name, Book favoriteBook)
    {
        Name = name;
        FavoriteBook = favoriteBook;
        _studentCount++; // Увеличиваем счетчик при создании нового студента
    }

    // Свойство для получения значения счетчика
    public static int StudentCount
    {
        get { return _studentCount; }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Начальное количество студентов в системе: {Student.StudentCount}");

        // Создание нескольких экземпляров класса Student
        Book book1 = new Book { Title = "Война и мир", Author = "Лев Толстой" };
        Student student1 = new Student("Иван Петров", book1);
        Console.WriteLine($"Количество студентов после создания первого: {Student.StudentCount}");

        Book book2 = new Book { Title = "1984", Author = "Джордж Оруэлл" };
        Student student2 = new Student("Анна Сидорова", book2);
        Console.WriteLine($"Количество студентов после создания второго: {Student.StudentCount}");

        // Копирование студента
        Student student3 = student1; // Копирование ссылки на объект
        // Копирование книги
        Book bookCopy = student2.FavoriteBook; // Копирование значения (значимого типа)

        // Изменения в копиях
        student3.Name = "Кирилл Иванов"; // Изменяем имя у скопированного студента
        bookCopy.Title = "Мастер и Маргарита"; // Изменяем название у скопированной книги

        // Вывод данных оригинального студента и книги
        Console.WriteLine($"\nОригинальный студент: {student1.Name}, Любимая книга: {student1.FavoriteBook.Title} (Автор: {student1.FavoriteBook.Author})");
        Console.WriteLine($"Скопированный студент: {student3.Name}, Любимая книга: {student3.FavoriteBook.Title} (Автор: {student3.FavoriteBook.Author})");
        Console.WriteLine($"Скопированная книга: {bookCopy.Title} (Автор: {book2.Author})");

        // Результаты эксперимента
        Console.WriteLine("\nУпрощенное объяснение:");
        Console.WriteLine("- Изменение имени у скопированного студента не повлияло на оригинал, так как класс Student является ссылочным типом, и мы скопировали ссылку на оригинальный объект.");
        Console.WriteLine("- Изменение названия у скопированной книги повлияло только на копию, так как структура (Book) является типом-значением, и мы работаем с отдельной копией.");
    }
}