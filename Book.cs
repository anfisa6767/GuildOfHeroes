public class Book {
    public string Name { get; private set; }
    public string Author { get; private set; }
    public int Pages { get; private set; }
    public int Year { get; private set; }
    public bool IsFree { get; private set; }

    public bool IsOld {
        get {
            return Year < 1900;
        }
    }

    public Book(string name, string author, int pages, int year) {
        if (name == null || name == "") {
            Name = "Без названия";
        } else {
            Name = name;
        }

        if (author == null || author == "") {
            Author = "Неизвестный автор";
        } else {
            Author = author;
        }

        if (pages <= 0) {
            Pages = 100;
        } else {
            Pages = pages;
        }

        if (year <= 0) {
            Year = 2000;
        } else {
            Year = year;
        }

        IsFree = true;
    }

    public void TakeBook() {
        if (!IsFree) {
            return;
        }

        IsFree = false;
    }

    public void ReturnBook() {
        if (IsFree) {
            return;
        }

        IsFree = true;
    }

    public string GetInfo() {
        string status = IsFree ? "Свободна" : "На руках";
        return $"Книга: {Name} | Автор: {Author} | Страниц: {Pages} | Год: {Year} | Статус: {status}";
    }
}
