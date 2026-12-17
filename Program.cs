Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

Console.WriteLine($"До вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(25);
anastasia.TakeDamage(30);

Console.WriteLine($"После вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(-20);
Console.WriteLine($"После неверного урона: {yaroslav.Health}");

artem.TakeDamage(200);
Console.WriteLine($"После сильного урона, Артём: {artem.Health}");

yaroslav.Heal(10);
yaroslav.GainExperience(40);
yaroslav.GainExperience(25);

Console.WriteLine($"После лечения, Ярослав: {yaroslav.Health}");
Console.WriteLine($"Опыт Ярослава: {yaroslav.Experience}");

Console.WriteLine();
Console.WriteLine($"Ярослав жив: {yaroslav.IsAlive()}");
Console.WriteLine($"Артём жив: {artem.IsAlive()}");

Console.WriteLine();
Console.WriteLine(yaroslav.GetInfo());
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine(artem.GetInfo());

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
