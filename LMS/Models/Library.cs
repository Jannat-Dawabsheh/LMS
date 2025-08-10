using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Models
{
    internal class Library
    { 
        static public List<Book> BorrowedBooks = new List<Book>();
        public List<AbstractPerson> Members=new List<AbstractPerson>();

        public void AddBook(Book book)
        {
            BorrowedBooks.Add(book);

        }
        public void AddMember(AbstractPerson member)
        {
            Members.Add(member);
        }
        public Book FindBookById(int id)
        {
          
            foreach (Book book in BorrowedBooks)
            {
                if(book.Id == id) return book;
            }
            return null;

        }
        public AbstractPerson FindMemberById(int id)
        {
            foreach (AbstractPerson member in Members)
            {
                if (member.Id == id) return member;
            }
            return null;
        }
        public void DisplayAllBooks()
        {
            foreach (Book book in BorrowedBooks) {
                book.DisplayInfo();
            }
        }
        public void DisplayAllMembers()
        {
            foreach (Member member in Members)
            {
                member.DisplayInfo();
            }
        }
    }
}
