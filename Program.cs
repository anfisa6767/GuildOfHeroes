Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

yaroslav.Health = 75;

Console.WriteLine(">>> Герой 1 <<<");
Console.WriteLine($"Имя: {yaroslav.Name}");
Console.WriteLine($"Здоровье: {yaroslav.Health}");
Console.WriteLine($"Уровень: {yaroslav.Level}");
Console.WriteLine($"Опыт: {yaroslav.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 2 <<<");
Console.WriteLine($"Имя: {anastasia.Name}");
Console.WriteLine($"Здоровье: {anastasia.Health}");
Console.WriteLine($"Уровень: {anastasia.Level}");
Console.WriteLine($"Опыт: {anastasia.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 3 <<<");
Console.WriteLine($"Имя: {artem.Name}");
Console.WriteLine($"Здоровье: {artem.Health}");
Console.WriteLine($"Уровень: {artem.Level}");
Console.WriteLine($"Опыт: {artem.Experience}");





Console.WriteLine();
Console.WriteLine("===============================");
Console.WriteLine();

Book b1 = new Book("Война и мир", "Лев Толстой", 1300, 1869);
Book b2 = new Book("Тихий Дон", "Михаил Шолохов", 1600, 1928);
Book b3 = new Book("Евгений Онегин", "Александр Пушкин", 224, 1833);

b1.IsFree = false;

Console.WriteLine(">>> Книга 1 <<<");
Console.WriteLine($"Название: {b1.Name}");
Console.WriteLine($"Автор: {b1.Author}");
Console.WriteLine($"Страниц: {b1.Pages}");
Console.WriteLine($"Год издания: {b1.Year}");
Console.WriteLine($"Свободна: {b1.IsFree}");

Console.WriteLine();

Console.WriteLine(">>> Книга 2 <<<");
Console.WriteLine($"Название: {b2.Name}");
Console.WriteLine($"Автор: {b2.Author}");
Console.WriteLine($"Страниц: {b2.Pages}");
Console.WriteLine($"Год издания: {b2.Year}");
Console.WriteLine($"Свободна: {b2.IsFree}");

Console.WriteLine();

Console.WriteLine(">>> Книга 3 <<<");
Console.WriteLine($"Название: {b3.Name}");
Console.WriteLine($"Автор: {b3.Author}");
Console.WriteLine($"Страниц: {b3.Pages}");
Console.WriteLine($"Год издания: {b3.Year}");
Console.WriteLine($"Свободна: {b3.IsFree}");
