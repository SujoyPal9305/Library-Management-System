using LMSystem.Models;

namespace LMSystem.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        if (!context.Users.Any())
        {
            context.Users.Add(new AppUser
            {
                Email = "admin@lms.local",
                Username = "admin",
                PasswordHash = PasswordHasher.Hash("12345")
            });
            context.SaveChanges();
        }

        if (!context.Books.Any())
        {
            context.Books.AddRange(
                new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt and David Thomas", ISBN = "978-0201616224", PublishedDate = new DateTime(2021, 10, 30) },
                new Book { Title = "Design Pattern using C#",  Author = "Robert C. Martin",             ISBN = "978-0132350884", PublishedDate = new DateTime(2023, 8, 1) },
                new Book { Title = "Mastering ASP.NET Core",   Author = "Pranaya Kumar Rout",           ISBN = "978-0451616235", PublishedDate = new DateTime(2022, 11, 22) },
                new Book { Title = "SQL Server with DBA",      Author = "Rakesh Kumar",                 ISBN = "978-4562350123", PublishedDate = new DateTime(2020, 8, 15) },
                new Book { Title = "Clean Code",               Author = "Robert C. Martin",             ISBN = "978-0132350111", PublishedDate = new DateTime(2008, 8, 11) },
                new Book { Title = "Introduction to Algorithms", Author = "Cormen, Leiserson, Rivest", ISBN = "978-0262033848", PublishedDate = new DateTime(2009, 7, 31) },
                new Book { Title = "The C Programming Language", Author = "Kernighan and Ritchie",      ISBN = "978-0131103627", PublishedDate = new DateTime(1988, 3, 22) },
                new Book { Title = "Refactoring",              Author = "Martin Fowler",                ISBN = "978-0201485677", PublishedDate = new DateTime(1999, 7, 8) }
            );
            context.SaveChanges();
        }

        if (!context.Students.Any())
        {
            context.Students.AddRange(
                new StudentModel { StudentName = "Alice Johnson",  Email = "alice.j@email.com",  Phone = "555-0101" },
                new StudentModel { StudentName = "Bob Smith",      Email = "bob.smith@email.com", Phone = "555-0102" },
                new StudentModel { StudentName = "Charlie Brown",  Email = "charlie.b@email.com", Phone = "555-0103" },
                new StudentModel { StudentName = "Diana Prince",   Email = "diana.p@email.com",  Phone = "555-0104" },
                new StudentModel { StudentName = "Evan Wright",    Email = "evan.w@email.com",   Phone = "555-0105" },
                new StudentModel { StudentName = "Fiona Gallagher", Email = "fiona.g@email.com", Phone = "555-0106" },
                new StudentModel { StudentName = "George Miller",  Email = "george.m@email.com", Phone = "555-0107" }
            );
            context.SaveChanges();
        }

        if (!context.Librarians.Any())
        {
            context.Librarians.AddRange(
                new LibrarianModel { Name = "Sarah Connor",  Age = 34, Phone = "555-0201" },
                new LibrarianModel { Name = "John Doe",      Age = 28, Phone = "555-0202" },
                new LibrarianModel { Name = "Michael Scott", Age = 45, Phone = "555-0203" },
                new LibrarianModel { Name = "Ellen Ripley",  Age = 39, Phone = "555-0204" },
                new LibrarianModel { Name = "James Bond",    Age = 40, Phone = "555-0205" },
                new LibrarianModel { Name = "Nora Adams",    Age = 31, Phone = "555-0206" }
            );
            context.SaveChanges();
        }

        if (!context.Magazines.Any())
        {
            context.Magazines.AddRange(
                new Magazine { Title = "National Geographic Vol 45", Publisher = "NatGeo Society", PublishedDate = new DateTime(2026, 7, 1) },
                new Magazine { Title = "Vogue Fashion Summer",       Publisher = "Conde Nast",     PublishedDate = new DateTime(2026, 6, 15) },
                new Magazine { Title = "Forbes 30 Under 30",         Publisher = "Forbes Media",   PublishedDate = new DateTime(2026, 7, 10), IsAvailable = false },
                new Magazine { Title = "PC Gamer Ultimate",          Publisher = "Future US",      PublishedDate = new DateTime(2026, 7, 5) },
                new Magazine { Title = "Scientific American",        Publisher = "Springer Nature", PublishedDate = new DateTime(2026, 6, 28) },
                new Magazine { Title = "TIME Weekly",                Publisher = "TIME USA",       PublishedDate = new DateTime(2026, 7, 12) }
            );
            context.SaveChanges();
        }

        if (!context.Newspapers.Any())
        {
            context.Newspapers.AddRange(
                new Newspaper { Title = "The Daily Times",       Publisher = "Global Media Group", PublishedDate = new DateTime(2026, 7, 22) },
                new Newspaper { Title = "Financial Chronicle",   Publisher = "WallSt Press",       PublishedDate = new DateTime(2026, 7, 21) },
                new Newspaper { Title = "Tech Weekly News",      Publisher = "Silicon Valley Pubs", PublishedDate = new DateTime(2026, 7, 20) },
                new Newspaper { Title = "Metro Morning Post",    Publisher = "City Press House",   PublishedDate = new DateTime(2026, 7, 22) },
                new Newspaper { Title = "Saturday Sports Herald", Publisher = "Global Media Group", PublishedDate = new DateTime(2026, 7, 18), IsAvailable = false },
                new Newspaper { Title = "Evening Standard",      Publisher = "City Press House",   PublishedDate = new DateTime(2026, 7, 19) }
            );
            context.SaveChanges();
        }

        var bookMeta = new Dictionary<string, (string Cover, string Desc)>
        {
            ["The Pragmatic Programmer"]    = ("https://covers.openlibrary.org/b/isbn/9780201616224-L.jpg", "A classic guide to pragmatic software craftsmanship, packed with timeless advice."),
            ["Design Pattern using C#"]     = ("https://covers.openlibrary.org/b/isbn/9780201633610-L.jpg", "Reusable object-oriented design patterns with practical, real-world examples."),
            ["Mastering ASP.NET Core"]      = ("https://placehold.co/300x450/6366f1/ffffff?text=ASP.NET+Core", "A hands-on tour of building modern web apps with ASP.NET Core MVC."),
            ["SQL Server with DBA"]         = ("https://placehold.co/300x450/0ea5e9/ffffff?text=SQL+Server", "Database administration essentials for SQL Server, from queries to tuning."),
            ["Clean Code"]                  = ("https://covers.openlibrary.org/b/isbn/9780132350884-L.jpg", "A handbook of agile software craftsmanship for readable, maintainable code."),
            ["Introduction to Algorithms"]  = ("https://covers.openlibrary.org/b/isbn/9780262033848-L.jpg", "The comprehensive reference on algorithms, from sorting to graph theory."),
            ["The C Programming Language"]   = ("https://covers.openlibrary.org/b/isbn/9780131103627-L.jpg", "The definitive introduction to C by its creators, Kernighan and Ritchie."),
            ["Refactoring"]                 = ("https://covers.openlibrary.org/b/isbn/9780201485677-L.jpg", "Improving the design of existing code through disciplined, safe transformations.")
        };
        bool changed = false;
        foreach (var b in context.Books)
        {
            if (b.Title != null && bookMeta.TryGetValue(b.Title, out var m))
            {
                if (string.IsNullOrEmpty(b.CoverImageUrl)) { b.CoverImageUrl = m.Cover; changed = true; }
                if (string.IsNullOrEmpty(b.Description))    { b.Description   = m.Desc;  changed = true; }
            }
        }

        var magDesc = new Dictionary<string, string>
        {
            ["National Geographic Vol 45"] = "Stunning photography and long-form science and exploration journalism.",
            ["Vogue Fashion Summer"]       = "The season's fashion, style and culture from the pages of Vogue.",
            ["Forbes 30 Under 30"]         = "Profiles of young founders and innovators reshaping business.",
            ["PC Gamer Ultimate"]          = "Reviews, hardware guides and deep dives for PC gaming enthusiasts.",
            ["Scientific American"]        = "Accessible reporting on the latest research across the sciences.",
            ["TIME Weekly"]                = "Current affairs, politics and culture in a weekly digest."
        };
        foreach (var mag in context.Magazines)
        {
            if (mag.Title != null && magDesc.TryGetValue(mag.Title, out var d) && string.IsNullOrEmpty(mag.Description))
            { mag.Description = d; changed = true; }
        }

        var npDesc = new Dictionary<string, string>
        {
            ["The Daily Times"]        = "Daily national and international news coverage.",
            ["Financial Chronicle"]    = "Markets, business and economic analysis.",
            ["Tech Weekly News"]       = "The week in technology, startups and gadgets.",
            ["Metro Morning Post"]     = "City news, local events and community stories.",
            ["Saturday Sports Herald"] = "Weekend sports results, features and commentary.",
            ["Evening Standard"]       = "Evening roundup of the day's top stories."
        };
        foreach (var np in context.Newspapers)
        {
            if (np.Title != null && npDesc.TryGetValue(np.Title, out var d) && string.IsNullOrEmpty(np.Description))
            { np.Description = d; changed = true; }
        }

        if (changed) context.SaveChanges();
    }
}