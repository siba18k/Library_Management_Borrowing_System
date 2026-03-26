using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSW03A1.DataAccess
{
    public class Book
    {
        private int bookId;
        private string title;
        private bool isBorrowed;
        private string borrowedBy;

        // Constructor: used whenever a Book object is created
        public Book(int bookId, string title, bool isBorrowed, string borrowedBy)
        {
            this.bookId = bookId;
            this.title = title;
            this.isBorrowed = isBorrowed;
            this.borrowedBy = borrowedBy;
        }

        public int GetBookId()
        {
            return bookId;
        }

        public string GetTitle()
        {
            return title;
        }

        // Return true if the book is borrowed, otherwise false
        public bool GetIsBorrowed()
        {
            return isBorrowed;
        }

        public string GetBorrowedBy()
        {
            return borrowedBy;
        }

        // Mark the book as borrowed
        public void BorrowBook(string username)
        {
            this.isBorrowed = true;
            this.borrowedBy = username;
        }

        // Mark the book as returned
        public void ReturnBook()
        {
            this.isBorrowed = false;
            this.borrowedBy = "";
        }
    }
}
