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

b1.TakeBook();
Console.WriteLine($"После выдачи, Война и мир свободна: {b1.IsFree}");

b1.TakeBook();
Console.WriteLine($"После повторной выдачи: {b1.IsFree}");

b1.ReturnBook();
Console.WriteLine($"После возврата, Война и мир свободна: {b1.IsFree}");

Console.WriteLine();
Console.WriteLine($"Война и мир старая книга: {b1.IsOld()}");
Console.WriteLine($"Тихий Дон старая книга: {b2.IsOld()}");

Console.WriteLine();
Console.WriteLine(b1.GetInfo());
Console.WriteLine(b2.GetInfo());
Console.WriteLine(b3.GetInfo());
