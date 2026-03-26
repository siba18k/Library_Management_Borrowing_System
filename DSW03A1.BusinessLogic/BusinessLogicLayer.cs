using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using DSW03A1.DataAccess;

namespace DSW03A.BusinessLogic
{
    public class BusinessLogicLayer
    {
        // this method checks if the username and password match any user in the file
        // if it matches, we log the user in by saving session info
        public static string Login(string username, string password)
        {
            // get all users from the data layer
            List<User> users = DataAccessLayer.GetUsers();

            // loop through all users to find a match
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].GetUsername() == username && users[i].GetPassword() == password)
                {
                    // store who is logged in and their role
                    SessionContext.SetSession(users[i].GetUsername(), users[i].GetRole());

                    return "Login successful";
                }
            }

            // if no match found
            return "ERROR: Invalid username or password";
        }

        // this just logs the user out by clearing session info
        public static string Logout()
        {
            SessionContext.ClearSession();
            return "Logout successful";
        }

        // this shows only books that are not borrowed
        // used by students to see what they can borrow
        public static string ViewAvailableBooks()
        {
            List<Book> books = DataAccessLayer.GetBooks();
            string result = "";

            // only add books that are available
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].GetIsBorrowed() == false)
                {
                    result += books[i].GetBookId() + " - " + books[i].GetTitle() + Environment.NewLine;
                }
            }

            // if nothing was found
            if (result == "")
            {
                return "No books found";
            }

            return result;
        }

        // this shows all books, including who borrowed them
        // mainly used by librarian
        public static string ViewAllBooks()
        {
            List<Book> books = DataAccessLayer.GetBooks();
            string result = "";

            for (int i = 0; i < books.Count; i++)
            {
                result += books[i].GetBookId() + " - " +
                          books[i].GetTitle() +
                          " | Borrowed: " + books[i].GetIsBorrowed() +
                          " | Borrowed By: " + books[i].GetBorrowedBy() +
                          Environment.NewLine;
            }

            if (result == "")
            {
                return "No books found";
            }

            return result;
        }

        // this shows books that the current logged-in student borrowed
        public static string ViewMyBorrowedBooks()
        {
            List<Book> books = DataAccessLayer.GetBooks();
            string result = "";

            // if no one is logged in, just return empty
            if (SessionContext.GetIsLoggedIn() == false)
            {
                return "No books found";
            }

            // check which books belong to this user
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].GetBorrowedBy() == SessionContext.GetUsername())
                {
                    result += books[i].GetBookId() + " - " + books[i].GetTitle() + Environment.NewLine;
                }
            }

            if (result == "")
            {
                return "No books found";
            }

            return result;
        }

        // this lets a student borrow a book using its ID
        public static string BorrowBook(int bookId)
        {
            // must be logged in first
            if (SessionContext.GetIsLoggedIn() == false)
            {
                return "ERROR: You must login first";
            }

            // only students can borrow
            if (SessionContext.GetRole() != "Student")
            {
                return "ERROR: Only students can borrow books";
            }

            List<Book> books = DataAccessLayer.GetBooks();

            // look for the book
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].GetBookId() == bookId)
                {
                    // check if it's already taken
                    if (books[i].GetIsBorrowed() == true)
                    {
                        return "ERROR: Book is already borrowed";
                    }

                    // mark it as borrowed and save changes
                    books[i].BorrowBook(SessionContext.GetUsername());
                    DataAccessLayer.SaveBooks(books);

                    return "Book borrowed successfully";
                }
            }

            return "ERROR: Book not found";
        }

        // this lets the librarian add a new book
        public static string AddBook(string title)
        {
            // must be logged in
            if (SessionContext.GetIsLoggedIn() == false)
            {
                return "ERROR: You must login first";
            }

            // only librarian can add books
            if (SessionContext.GetRole() != "Librarian")
            {
                return "ERROR: Only librarians can add books";
            }

            // title can't be empty
            if (title.Trim() == "")
            {
                return "Book title cannot be empty";
            }

            List<Book> books = DataAccessLayer.GetBooks();
            int newId = 1;

            // get next ID based on last book
            if (books.Count > 0)
            {
                newId = books[books.Count - 1].GetBookId() + 1;
            }

            // create new book and save it
            Book newBook = new Book(newId, title, false, "");
            DataAccessLayer.AddBook(newBook);

            return "Book added successfully";
        }

        // this lets librarian mark a book as returned
        public static string ReturnBook(int bookId)
        {
            // must be logged in
            if (SessionContext.GetIsLoggedIn() == false)
            {
                return "ERROR: You must login first";
            }

            // only librarian can return books
            if (SessionContext.GetRole() != "Librarian")
            {
                return "ERROR: Only librarians can mark books as returned";
            }

            List<Book> books = DataAccessLayer.GetBooks();

            // search for the book
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].GetBookId() == bookId)
                {
                    // make sure it was actually borrowed
                    if (books[i].GetIsBorrowed() == false)
                    {
                        return "ERROR: Book was not borrowed";
                    }

                    // mark it as returned and save changes
                    books[i].ReturnBook();
                    DataAccessLayer.SaveBooks(books);

                    return "Book returned successfully";
                }
            }

            return "ERROR: Book not found";
        }
    }
}