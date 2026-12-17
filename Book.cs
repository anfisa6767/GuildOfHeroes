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
}
