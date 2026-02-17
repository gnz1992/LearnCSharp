# Project 2: Library Book System

**Difficulty:** Beginner+
**OOP Focus:** Encapsulation, Properties with validation, Enums, Object relationships

---

## The Story

A small library needs software to track its book inventory. Librarians need to
check books in and out, search the catalog, and see which books are currently
borrowed and by whom.

---

## What you need to build

### Enums to create

**`BookStatus`**
- Values: `Available`, `CheckedOut`, `Reserved`, `Lost`

**`BookGenre`**
- Values at minimum: `Fiction`, `NonFiction`, `Science`, `History`, `Technology`, `Other`

---

### Classes to create

**`Book`**
- Properties: Title, Author, ISBN (unique identifier), Genre, Status
- The **ISBN cannot be changed** after a book is created (think: how do you enforce this with properties?)
- The **Status should not be settable from outside** the Book class directly - only through methods
- Methods:
  - `CheckOut(string borrowerName)` - marks the book as CheckedOut, stores who borrowed it. Fails if not Available.
  - `Return()` - marks the book as Available, clears the borrower. Fails if not CheckedOut.
  - `MarkAsLost()` - marks the book as Lost
  - `Reserve(string borrowerName)` - marks as Reserved. Fails if not Available.
- A `Borrower` property that is `null` when the book is Available
- `ToString()` should show: title, author, ISBN, and current status

**`Library`**
- Properties: Name, a collection of all Books
- Methods:
  - `AddBook(Book book)` - adds a book; reject duplicates (same ISBN)
  - `RemoveBook(string isbn)` - removes a book (only if Available)
  - `FindByISBN(string isbn)` - returns the book or null
  - `FindByTitle(string title)` - returns all matching books (partial match, case-insensitive)
  - `FindByAuthor(string author)` - returns all books by that author
  - `FindByGenre(BookGenre genre)` - returns all books in that genre
  - `GetCheckedOutBooks()` - returns all currently checked-out books
  - `GetAvailableBooks()` - returns all available books
  - `PrintCatalog()` - prints all books, grouped by status

**`Program.cs`**
- Creates a Library with at least 8 books across different genres
- Demonstrates: adding books, checking out, returning, searching, printing catalog

---

## Example console output

```
=== City Library Catalog ===

[AVAILABLE]
  "Clean Code" by Robert Martin | ISBN: 978-0132350884 | Genre: Technology
  "Sapiens" by Yuval Harari     | ISBN: 978-0062316097 | Genre: History
  ...

[CHECKED OUT]
  "The Hobbit" by J.R.R. Tolkien | ISBN: 978-0261102217 | Borrowed by: Alice

[RESERVED]
  ...

---
Search results for author "Martin":
  "Clean Code" - Available
  "The Clean Coder" - Available

Checking out "The Hobbit" for Bob...
Error: "The Hobbit" is already checked out by Alice.
```

---

## Requirements & Constraints

- Protect `Status` - it should only change through the methods (`CheckOut`, `Return`, etc.)
- ISBN must be set in the constructor and never changed (read-only after creation)
- `CheckOut` on an already checked-out book should print an informative error, not crash
- `Return` on an available book should also be handled gracefully

---

## Hints (not code - just direction)

- To make a property read-only after construction, use `{ get; }` with no setter - set it only in the constructor
- For `FindByTitle` with partial/case-insensitive matching, look at `string.Contains()` and `StringComparison.OrdinalIgnoreCase`
- Store the borrower name as a `private string?` field (nullable) - it's only relevant to Book's internal methods
- Think carefully about what `private`, `public`, and `private set` mean for each property
- For `PrintCatalog` grouped by status: loop once per status value, printing books that match

---

## Bonus Challenges

1. **Due dates** - when a book is checked out, set a due date (e.g. 14 days from now). Show overdue books.
2. **Borrow history** - each book keeps a log of everyone who has ever borrowed it and when.
3. **Member system** - create a `LibraryMember` class; members can only borrow up to 3 books at a time.
4. **Waitlist** - if a book is checked out, a member can join a waitlist. When it's returned, notify the next person.
5. **Persistence** - save and load the library catalog from a JSON or CSV file on disk.
