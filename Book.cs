public class Book {
    public string Name;
    public string Author;
    public int Pages;
    public int Year;
    public bool IsFree;

    public Book(string name, string author, int pages, int year) {
        Name = name;
        Author = author;
        Pages = pages;
        Year = year;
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

    public bool IsOld() {
        return Year < 1900;
    }

    public string GetInfo() {
        return $"Книга: {Name} | Автор: {Author} | Страниц: {Pages} | Год: {Year} | Свободна: {IsFree}";
    }
}
