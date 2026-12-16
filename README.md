# Library Management & Borrowing System

A three-tier C# console application on .NET Framework 4.8.1 for managing library book borrowing and returns, with role-based menus for Students and Librarians and flat-file persistence.

![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8.1-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![App Type](https://img.shields.io/badge/App-Console-4D4D4D?style=flat-square)

## Overview

Built for the **DSW03A1 — Development Software 3A** module at the University of Johannesburg, this console application implements a multi-tier library borrowing system. Users sign in as either a **Student** or a **Librarian**, with session state held in `SessionContext` and book/user records persisted to local text files (`books.txt` and `users.txt`).

## Features

- **Role-based authentication (`SessionContext`)** — Authenticates username/password pairs from `users.txt` and routes users to either the Student or Librarian menu.
- **Student workflows** — View currently available (unborrowed) books, borrow a book by its numeric ID (preventing double-borrowing), and view books currently borrowed by the signed-in student.
- **Librarian workflows** — View all books along with borrow status and borrower username, add new books with auto-incremented numeric IDs, and mark borrowed books as returned.
- **Flat-file persistence (`DataAccessLayer`)** — Reads `users.txt` and `books.txt`, appends new books, and rewrites `books.txt` on borrow/return operations.

## Tech Stack

| Layer | Technology |
|-------|------------|
| Language & Runtime | C#, .NET Framework 4.8.1 |
| Presentation | Console Application (`DSWO3A1.Presentation`) |
| Business Logic | C# Class Library (`DSW03A1.BusinessLogic`) |
| Data Access | C# Class Library with `StreamReader` / `StreamWriter` (`DSW03A1.DataAccess`) |

## Architecture

```mermaid
flowchart LR
    UI["DSWO3A1.Presentation<br/>(Program.cs)"] --> BLL["DSW03A1.BusinessLogic<br/>(BusinessLogicLayer, SessionContext)"]
    BLL --> DAL["DSW03A1.DataAccess<br/>(DataAccessLayer, Book, User)"]
    DAL --> Files[("users.txt & books.txt")]
```

> **Note on folder naming:** The presentation project directory and solution file are named `DSWO3A1.Presentation` (with a letter `O` instead of `0`). This is preserved as-is to keep `.sln` and `.csproj` references intact.

| Project | Key Classes | Responsibility |
|---------|-------------|----------------|
| `DSWO3A1.Presentation` | `Program` | Console menus and user prompts (contains `DSWO3A1.Presentation.sln`) |
| `DSW03A1.BusinessLogic` | `BusinessLogicLayer`, `SessionContext` | Login/logout, role enforcement, borrow/add/return rules |
| `DSW03A1.DataAccess` | `DataAccessLayer`, `Book`, `User` | Domain models and CSV text file I/O |

## Data File Format

Place `users.txt` and `books.txt` in the executable output directory (e.g., `DSWO3A1.Presentation/bin/Debug/`):

**`users.txt`** (`username,password,role`, no header row):
```csv
thoko,123,Student
admin,admin123,Librarian
```

**`books.txt`** (`bookId,title,isBorrowed,borrowedBy`, no header row):
```csv
1,Database Systems,True,thoko
2,Networking Basics,False,
3,C# Programming,True,thoko
```

## Sample Console Output

```text
 LIBRARY BOOK BORROWING SYSTEM

1. Login
2. Exit
Enter choice: 1
Enter username: thoko
Enter password: 123
Login successful

Logged in as: thoko (Student)
1. View available books
2. Borrow book
3. View my borrowed books
4. Logout
Enter choice: 1
2 - Networking Basics
```

## Getting Started

### Prerequisites

- Windows with [Visual Studio 2022](https://visualstudio.microsoft.com/) (or Visual Studio 2019)
- **.NET Framework 4.8.1 Developer Pack**

### Build and Run

1. Clone the repository:
   ```bash
   git clone https://github.com/siba18k/Library_Management_Borrowing_System.git
   ```
2. Open `DSWO3A1.Presentation/DSWO3A1.Presentation.sln` in Visual Studio.
3. Ensure `DSWO3A1.Presentation` is set as the Startup Project.
4. Create `users.txt` and `books.txt` in `DSWO3A1.Presentation/bin/Debug/` using the format above.
5. Build and run with **F5**.

## What I Learned

- Enforcing role checks (`Student` vs. `Librarian`) inside `BusinessLogicLayer` ensures authorization rules hold regardless of how the UI invokes operations.
- Separating `SessionContext` from file I/O keeps active user state isolated from persistence concerns.
- Using `using` blocks around `StreamReader` and `StreamWriter` guarantees file handles are released cleanly before subsequent read/write cycles.

## Author

**Sibahle Dube** · [GitHub](https://github.com/siba18k) · [LinkedIn](https://www.linkedin.com/in/sibahle-dube-6553a8338/)
