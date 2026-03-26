using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.IO;

namespace DSW03A1.DataAccess
{
    public class DataAccessLayer
    {
        // just storing file names here so I don’t repeat them everywhere
        private static string usersFile = "users.txt";
        private static string booksFile = "books.txt";

        // this method reads users from the file and puts them into a list
        public static List<User> GetUsers()
        {
            List<User> users = new List<User>();

            // if the file doesn’t exist, just return empty list so program doesn’t crash
            if (File.Exists(usersFile) == false)
            {
                return users;
            }

            // (using) makes sure the file closes automatically after we are done
            using (StreamReader reader = new StreamReader(usersFile))
            {
                // keep reading until we reach the end of the file
                while (reader.EndOfStream == false)
                {
                    string line = reader.ReadLine();

                    // skip empty lines
                    if (line.Trim() == "")
                    {
                        continue;
                    }

                    // split the line into username, password, role
                    string[] parts = line.Split(',');

                    // create a user object and add it to the list
                    User user = new User(parts[0], parts[1], parts[2]);
                    users.Add(user);
                }
            }

            return users;
        }

        // this method reads all books from the file
        public static List<Book> GetBooks()
        {
            List<Book> books = new List<Book>();

            // if file doesn’t exist, just return empty list
            if (File.Exists(booksFile) == false)
            {
                return books;
            }

            using (StreamReader reader = new StreamReader(booksFile))
            {
                while (reader.EndOfStream == false)
                {
                    string line = reader.ReadLine();

                    // skip empty lines
                    if (line.Trim() == "")
                    {
                        continue;
                    }

                    // split line into parts
                    string[] parts = line.Split(',');

                    // borrowedBy might be empty, so default it to ""
                    string borrowedBy = "";

                    if (parts.Length > 3)
                    {
                        borrowedBy = parts[3];
                    }

                    // create book object from file data
                    Book book = new Book(
                        Convert.ToInt32(parts[0]),
                        parts[1],
                        Convert.ToBoolean(parts[2]),
                        borrowedBy
                    );

                    books.Add(book);
                }
            }

            return books;
        }

        // this method rewrites the whole books file (used after borrow/return)
        public static void SaveBooks(List<Book> books)
        {
            // false = overwrite everything in the file
            using (StreamWriter writer = new StreamWriter(booksFile, false))
            {
                for (int i = 0; i < books.Count; i++)
                {
                    // build one line per book
                    string line = books[i].GetBookId() + "," +
                                  books[i].GetTitle() + "," +
                                  books[i].GetIsBorrowed() + "," +
                                  books[i].GetBorrowedBy();

                    writer.WriteLine(line);
                }
            }
        }

        // this method adds a new book at the end of the file
        public static void AddBook(Book book)
        {
            // build the line to save
            string line = book.GetBookId() + "," +
                          book.GetTitle() + "," +
                          book.GetIsBorrowed() + "," +
                          book.GetBorrowedBy();

            // true = don’t delete existing data, just add to the end
            using (StreamWriter writer = new StreamWriter(booksFile, true))
            {
                writer.WriteLine(line);
            }
        }
    }
}