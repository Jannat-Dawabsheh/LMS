using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Models
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public bool IsAvailable { get; set; }
        public Book(int Id, string Title, string AuthorName) {
            this.Id = Id;
            this.Title = Title;
            this.AuthorName = AuthorName;
            IsAvailable = true;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Book Id: {Id}  , Book title: {Title} , by: {AuthorName}  ,isAvailable: {IsAvailable}   ");
        }
    }
}
