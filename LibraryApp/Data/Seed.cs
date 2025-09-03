using LibraryApp.Models;

namespace LibraryApp.Data
{
    public static class Seed
    {
        public static void Init(AppDbContext db)
        {
            db.Book.AddRange(
                new Book
                {
                    Title = "Atomic Habits",
                    Author = "James Clear",
                    Genre = "Self-Improvement",
                    Summary = "Practical strategies for building good habits and breaking bad ones.",
                    Tags = "habits, psychology, productivity"
                },
                new Book
                {
                    Title = "Educated",
                    Author = "Tara Westover",
                    Genre = "Memoir",
                    Summary = "A memoir about growing up in a survivalist family and pursuing education.",
                    Tags = "memoir, resilience, education"
                },
                new Book
                {
                    Title = "The Pragmatic Programmer",
                    Author = "Andrew Hunt, David Thomas",
                    Genre = "Software Engineering",
                    Summary = "Classic guide to pragmatic software development and craftsmanship.",
                    Tags = "programming, craftsmanship, coding"
                },
                new Book
                {
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Genre = "Software Engineering",
                    Summary = "Best practices for writing clean, maintainable, and efficient code.",
                    Tags = "software, engineering, best practices"
                },
                new Book
                {
                    Title = "Sapiens: A Brief History of Humankind",
                    Author = "Yuval Noah Harari",
                    Genre = "History",
                    Summary = "Explores the history and impact of Homo sapiens on the world.",
                    Tags = "history, anthropology, evolution"
                },
                new Book
                {
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    Genre = "Classic Fiction",
                    Summary = "A powerful story about racial injustice and childhood in the Deep South.",
                    Tags = "classic, racism, justice"
                },
                new Book
                {
                    Title = "The Lean Startup",
                    Author = "Eric Ries",
                    Genre = "Business",
                    Summary = "How startups can innovate continuously and adapt quickly.",
                    Tags = "startup, business, innovation"
                },
                new Book
                {
                    Title = "1984",
                    Author = "George Orwell",
                    Genre = "Fiction",
                    Summary = "Dystopian novel exploring surveillance, control, and totalitarianism.",
                    Tags = "fiction, dystopia, politics"
                }
            );

            db.SaveChanges();
        }
    }
}
