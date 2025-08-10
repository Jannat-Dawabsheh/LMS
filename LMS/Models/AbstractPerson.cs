using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Models;

internal abstract class AbstractPerson
{
    public int Id { get; set; }
    public string Name { get; set; }
    List<Book> BorrowedBooks = new List<Book>();
    public AbstractPerson() { }
    public abstract void DisplayInfo();

    public void BorrowBook(Book book) {
        foreach(Book book2 in Library.BorrowedBooks)
        if ( book2.Id==book.Id && book2.IsAvailable==false) { Console.WriteLine("This book have already borrowed."); return; }
        BorrowedBooks.Add(book); book.IsAvailable = false; Console.WriteLine("This book borrowed successfully."); 
    }
    public void ReturnBook(Book book) {
        if (BorrowedBooks.Contains(book)) { BorrowedBooks.Remove(book); book.IsAvailable = true; Console.WriteLine("This book returened successfully."); }
        else { Console.WriteLine("This book is not borrowed."); }
    }  
    public void DisplayBorrowedBooks() {
        foreach (Book book in BorrowedBooks) { 
            book.DisplayInfo();
        }
    }

}
