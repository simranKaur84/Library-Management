using LibraryManagementApiEF.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApiEF
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

            // ✅ Skip migration for InMemory (used in integration tests), run it only for relational DBs
            if (context.Database.IsRelational())
                await context.Database.MigrateAsync();
            else
                await context.Database.EnsureCreatedAsync();

            // Roles
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole<int>("Admin"));

            if (!await roleManager.RoleExistsAsync("Customer"))
                await roleManager.CreateAsync(new IdentityRole<int>("Customer"));

            // Admin user
            var adminEmail = "admin@library.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    Name = "Admin User",
                    UserName = adminEmail,
                    Email = adminEmail,
                    IsActive = true
                };

                var createAdmin = await userManager.CreateAsync(adminUser, "Admin@123");
                if (createAdmin.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }
            else
            {
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                    await userManager.AddToRoleAsync(adminUser, "Admin");

                if (await userManager.IsInRoleAsync(adminUser, "Customer"))
                    await userManager.RemoveFromRoleAsync(adminUser, "Customer");
            }

            // Make all existing AspNetUsers = Customer except admin@library.com
            var allUsers = await userManager.Users.ToListAsync();

            foreach (var user in allUsers)
            {
                if (string.Equals(user.Email, adminEmail, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (await userManager.IsInRoleAsync(user, "Admin"))
                    await userManager.RemoveFromRoleAsync(user, "Admin");

                if (!await userManager.IsInRoleAsync(user, "Customer"))
                    await userManager.AddToRoleAsync(user, "Customer");
            }

            // Authors
            if (!await context.Authors.AnyAsync())
            {
                var authors = new List<Author>
                {
                    new Author { Name = "Paulo Coelho", Nationality = "Brazilian" },
                    new Author { Name = "James Clear", Nationality = "American" },
                    new Author { Name = "Robert C. Martin", Nationality = "American" },
                    new Author { Name = "J.K. Rowling", Nationality = "British" },
                    new Author { Name = "George Orwell", Nationality = "British" },
                    new Author { Name = "Harper Lee", Nationality = "American" },
                    new Author { Name = "F. Scott Fitzgerald", Nationality = "American" },
                    new Author { Name = "Jane Austen", Nationality = "British" },
                    new Author { Name = "Mark Twain", Nationality = "American" },
                    new Author { Name = "Agatha Christie", Nationality = "British" },
                    new Author { Name = "Dan Brown", Nationality = "American" },
                    new Author { Name = "Stephen King", Nationality = "American" },
                    new Author { Name = "Yuval Noah Harari", Nationality = "Israeli" },
                    new Author { Name = "Robin Sharma", Nationality = "Canadian" },
                    new Author { Name = "Napoleon Hill", Nationality = "American" },
                    new Author { Name = "Eckhart Tolle", Nationality = "German" },
                    new Author { Name = "Khaled Hosseini", Nationality = "Afghan-American" },
                    new Author { Name = "John Green", Nationality = "American" },
                    new Author { Name = "Arundhati Roy", Nationality = "Indian" },
                    new Author { Name = "Chetan Bhagat", Nationality = "Indian" }
                };

                context.Authors.AddRange(authors);
                await context.SaveChangesAsync();
            }

            // Branches
            if (!await context.LibraryBranches.AnyAsync())
            {
                var branches = new List<LibraryBranch>
                {
                    new LibraryBranch { Name = "Central Library", Address = "101 Main Street", City = "Toronto", ContactNumber = "4160000001", WorkingHours = "9 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "North Branch", Address = "12 North Avenue", City = "Toronto", ContactNumber = "4160000002", WorkingHours = "9 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "South Branch", Address = "55 South Road", City = "Mississauga", ContactNumber = "4160000003", WorkingHours = "10 AM - 7 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "East Branch", Address = "88 East Street", City = "Brampton", ContactNumber = "4160000004", WorkingHours = "9 AM - 5 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "West Branch", Address = "23 West Boulevard", City = "Oakville", ContactNumber = "4160000005", WorkingHours = "8 AM - 4 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Riverdale Branch", Address = "9 Riverdale Lane", City = "Markham", ContactNumber = "4160000006", WorkingHours = "9 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Hilltop Branch", Address = "76 Hilltop Drive", City = "Vaughan", ContactNumber = "4160000007", WorkingHours = "10 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Maple Branch", Address = "44 Maple Crescent", City = "Richmond Hill", ContactNumber = "4160000008", WorkingHours = "9 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Oakwood Branch", Address = "18 Oakwood Street", City = "Ajax", ContactNumber = "4160000009", WorkingHours = "9 AM - 5 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Lakeside Branch", Address = "61 Lakeside Avenue", City = "Pickering", ContactNumber = "4160000010", WorkingHours = "10 AM - 7 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Parkview Branch", Address = "29 Parkview Road", City = "Whitby", ContactNumber = "4160000011", WorkingHours = "9 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Downtown Branch", Address = "300 Downtown Plaza", City = "Toronto", ContactNumber = "4160000012", WorkingHours = "9 AM - 8 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Uptown Branch", Address = "411 Uptown Street", City = "Toronto", ContactNumber = "4160000013", WorkingHours = "9 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Heritage Branch", Address = "72 Heritage Way", City = "Milton", ContactNumber = "4160000014", WorkingHours = "8 AM - 4 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Sunrise Branch", Address = "14 Sunrise Court", City = "Burlington", ContactNumber = "4160000015", WorkingHours = "9 AM - 5 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Sunset Branch", Address = "90 Sunset Drive", City = "Hamilton", ContactNumber = "4160000016", WorkingHours = "10 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Meadow Branch", Address = "11 Meadow Lane", City = "Waterloo", ContactNumber = "4160000017", WorkingHours = "9 AM - 6 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Cedar Branch", Address = "62 Cedar Avenue", City = "Kitchener", ContactNumber = "4160000018", WorkingHours = "9 AM - 5 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Pine Branch", Address = "27 Pine Street", City = "Guelph", ContactNumber = "4160000019", WorkingHours = "10 AM - 7 PM", IsBranchActive = true },
                    new LibraryBranch { Name = "Valley Branch", Address = "83 Valley Road", City = "Cambridge", ContactNumber = "4160000020", WorkingHours = "9 AM - 6 PM", IsBranchActive = true }
                };

                context.LibraryBranches.AddRange(branches);
                await context.SaveChangesAsync();
            }

            // Customers
            if (!await context.Customers.AnyAsync())
            {
                var customers = new List<Customer>
                {
                    new Customer { FirstName = "Aarav", LastName = "Sharma", Email = "aarav1@example.com", ContactNumber = "6470000001", LibraryCardId = "LIB1001", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Diya", LastName = "Patel", Email = "diya2@example.com", ContactNumber = "6470000002", LibraryCardId = "LIB1002", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Rohan", LastName = "Mehta", Email = "rohan3@example.com", ContactNumber = "6470000003", LibraryCardId = "LIB1003", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Anaya", LastName = "Singh", Email = "anaya4@example.com", ContactNumber = "6470000004", LibraryCardId = "LIB1004", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Kabir", LastName = "Verma", Email = "kabir5@example.com", ContactNumber = "6470000005", LibraryCardId = "LIB1005", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Ishita", LastName = "Nair", Email = "ishita6@example.com", ContactNumber = "6470000006", LibraryCardId = "LIB1006", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Vivaan", LastName = "Gupta", Email = "vivaan7@example.com", ContactNumber = "6470000007", LibraryCardId = "LIB1007", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Meera", LastName = "Joshi", Email = "meera8@example.com", ContactNumber = "6470000008", LibraryCardId = "LIB1008", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Arjun", LastName = "Rao", Email = "arjun9@example.com", ContactNumber = "6470000009", LibraryCardId = "LIB1009", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Saanvi", LastName = "Kapoor", Email = "saanvi10@example.com", ContactNumber = "6470000010", LibraryCardId = "LIB1010", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Aditya", LastName = "Malhotra", Email = "aditya11@example.com", ContactNumber = "6470000011", LibraryCardId = "LIB1011", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Kiara", LastName = "Bansal", Email = "kiara12@example.com", ContactNumber = "6470000012", LibraryCardId = "LIB1012", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Reyansh", LastName = "Khanna", Email = "reyansh13@example.com", ContactNumber = "6470000013", LibraryCardId = "LIB1013", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Myra", LastName = "Arora", Email = "myra14@example.com", ContactNumber = "6470000014", LibraryCardId = "LIB1014", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Advait", LastName = "Jain", Email = "advait15@example.com", ContactNumber = "6470000015", LibraryCardId = "LIB1015", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Tara", LastName = "Chawla", Email = "tara16@example.com", ContactNumber = "6470000016", LibraryCardId = "LIB1016", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Yash", LastName = "Sethi", Email = "yash17@example.com", ContactNumber = "6470000017", LibraryCardId = "LIB1017", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Riya", LastName = "Oberoi", Email = "riya18@example.com", ContactNumber = "6470000018", LibraryCardId = "LIB1018", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Nikhil", LastName = "Desai", Email = "nikhil19@example.com", ContactNumber = "6470000019", LibraryCardId = "LIB1019", Password = "Pass@123", IsActive = true },
                    new Customer { FirstName = "Aanya", LastName = "Kohli", Email = "aanya20@example.com", ContactNumber = "6470000020", LibraryCardId = "LIB1020", Password = "Pass@123", IsActive = true }
                };

                context.Customers.AddRange(customers);
                await context.SaveChangesAsync();
            }

            // AppUsers for login
            var loginUsers = new List<(string Name, string Email)>
            {
                ("Aarav Sharma", "aarav1@example.com"),
                ("Diya Patel", "diya2@example.com"),
                ("Rohan Mehta", "rohan3@example.com"),
                ("Anaya Singh", "anaya4@example.com"),
                ("Kabir Verma", "kabir5@example.com"),
                ("Ishita Nair", "ishita6@example.com"),
                ("Vivaan Gupta", "vivaan7@example.com"),
                ("Meera Joshi", "meera8@example.com"),
                ("Arjun Rao", "arjun9@example.com"),
                ("Saanvi Kapoor", "saanvi10@example.com"),
                ("Aditya Malhotra", "aditya11@example.com"),
                ("Kiara Bansal", "kiara12@example.com"),
                ("Reyansh Khanna", "reyansh13@example.com"),
                ("Myra Arora", "myra14@example.com"),
                ("Advait Jain", "advait15@example.com"),
                ("Tara Chawla", "tara16@example.com"),
                ("Yash Sethi", "yash17@example.com"),
                ("Riya Oberoi", "riya18@example.com"),
                ("Nikhil Desai", "nikhil19@example.com"),
                ("Aanya Kohli", "aanya20@example.com")
            };

            foreach (var item in loginUsers)
            {
                var user = await userManager.FindByEmailAsync(item.Email);

                if (user == null)
                {
                    user = new AppUser
                    {
                        Name = item.Name,
                        UserName = item.Email,
                        Email = item.Email,
                        IsActive = true
                    };

                    var createResult = await userManager.CreateAsync(user, "Pass@123");
                    if (!createResult.Succeeded)
                        continue;
                }

                if (!await userManager.IsInRoleAsync(user, "Customer"))
                    await userManager.AddToRoleAsync(user, "Customer");

                if (await userManager.IsInRoleAsync(user, "Admin"))
                    await userManager.RemoveFromRoleAsync(user, "Admin");
            }

            // Books
            if (!await context.Books.AnyAsync())
            {
                var authors = await context.Authors
                    .OrderBy(a => a.Id)
                    .ToListAsync();

                var books = new List<Book>
                {
                    new Book { Title = "The Alchemist", AuthorId = authors[0].Id, AuthorName = authors[0].Name, ISBN = "9780061122415", Genre = "Fiction", Price = 19.99, NumberOfCopies = 5, Edition = "1st" },
                    new Book { Title = "Atomic Habits", AuthorId = authors[1].Id, AuthorName = authors[1].Name, ISBN = "9780735211292", Genre = "Self-Help", Price = 24.99, NumberOfCopies = 8, Edition = "1st" },
                    new Book { Title = "Clean Code", AuthorId = authors[2].Id, AuthorName = authors[2].Name, ISBN = "9780132350884", Genre = "Programming", Price = 39.99, NumberOfCopies = 4, Edition = "1st" },
                    new Book { Title = "Harry Potter and the Sorcerer's Stone", AuthorId = authors[3].Id, AuthorName = authors[3].Name, ISBN = "9780590353427", Genre = "Fantasy", Price = 29.99, NumberOfCopies = 6, Edition = "1st" },
                    new Book { Title = "1984", AuthorId = authors[4].Id, AuthorName = authors[4].Name, ISBN = "9780451524935", Genre = "Dystopian", Price = 14.99, NumberOfCopies = 7, Edition = "1st" },
                    new Book { Title = "To Kill a Mockingbird", AuthorId = authors[5].Id, AuthorName = authors[5].Name, ISBN = "9780060935467", Genre = "Classic", Price = 18.99, NumberOfCopies = 5, Edition = "1st" },
                    new Book { Title = "The Great Gatsby", AuthorId = authors[6].Id, AuthorName = authors[6].Name, ISBN = "9780743273565", Genre = "Classic", Price = 16.99, NumberOfCopies = 3, Edition = "1st" },
                    new Book { Title = "Pride and Prejudice", AuthorId = authors[7].Id, AuthorName = authors[7].Name, ISBN = "9780141439518", Genre = "Romance", Price = 15.99, NumberOfCopies = 4, Edition = "2nd" },
                    new Book { Title = "Adventures of Huckleberry Finn", AuthorId = authors[8].Id, AuthorName = authors[8].Name, ISBN = "9780486280615", Genre = "Adventure", Price = 13.99, NumberOfCopies = 2, Edition = "1st" },
                    new Book { Title = "Murder on the Orient Express", AuthorId = authors[9].Id, AuthorName = authors[9].Name, ISBN = "9780062693662", Genre = "Mystery", Price = 17.99, NumberOfCopies = 6, Edition = "1st" },
                    new Book { Title = "The Da Vinci Code", AuthorId = authors[10].Id, AuthorName = authors[10].Name, ISBN = "9780307474278", Genre = "Thriller", Price = 22.99, NumberOfCopies = 5, Edition = "1st" },
                    new Book { Title = "The Shining", AuthorId = authors[11].Id, AuthorName = authors[11].Name, ISBN = "9780307743657", Genre = "Horror", Price = 21.99, NumberOfCopies = 3, Edition = "1st" },
                    new Book { Title = "Sapiens", AuthorId = authors[12].Id, AuthorName = authors[12].Name, ISBN = "9780062316097", Genre = "History", Price = 25.99, NumberOfCopies = 7, Edition = "1st" },
                    new Book { Title = "The Monk Who Sold His Ferrari", AuthorId = authors[13].Id, AuthorName = authors[13].Name, ISBN = "9780062515674", Genre = "Self-Help", Price = 18.49, NumberOfCopies = 5, Edition = "1st" },
                    new Book { Title = "Think and Grow Rich", AuthorId = authors[14].Id, AuthorName = authors[14].Name, ISBN = "9781585424337", Genre = "Motivation", Price = 20.99, NumberOfCopies = 4, Edition = "1st" },
                    new Book { Title = "The Power of Now", AuthorId = authors[15].Id, AuthorName = authors[15].Name, ISBN = "9781577314806", Genre = "Spirituality", Price = 19.49, NumberOfCopies = 6, Edition = "1st" },
                    new Book { Title = "The Kite Runner", AuthorId = authors[16].Id, AuthorName = authors[16].Name, ISBN = "9781594631931", Genre = "Drama", Price = 23.50, NumberOfCopies = 5, Edition = "1st" },
                    new Book { Title = "The Fault in Our Stars", AuthorId = authors[17].Id, AuthorName = authors[17].Name, ISBN = "9780142424179", Genre = "Young Adult", Price = 17.50, NumberOfCopies = 7, Edition = "1st" },
                    new Book { Title = "The God of Small Things", AuthorId = authors[18].Id, AuthorName = authors[18].Name, ISBN = "9780679457312", Genre = "Literary Fiction", Price = 21.25, NumberOfCopies = 2, Edition = "1st" },
                    new Book { Title = "2 States", AuthorId = authors[19].Id, AuthorName = authors[19].Name, ISBN = "9788129115300", Genre = "Romance", Price = 14.75, NumberOfCopies = 5, Edition = "1st" }
                };

                context.Books.AddRange(books);
                await context.SaveChangesAsync();
            }

            // Borrowings
            if (!await context.Borrowings.AnyAsync())
            {
                var firstUser = await userManager.FindByEmailAsync("aarav1@example.com");
                var secondUser = await userManager.FindByEmailAsync("diya2@example.com");

                var firstBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "Atomic Habits");
                var secondBook = await context.Books.FirstOrDefaultAsync(b => b.Title == "1984");

                var borrowings = new List<Borrowing>();

                if (firstUser != null && firstBook != null && firstBook.NumberOfCopies > 0)
                {
                    borrowings.Add(new Borrowing
                    {
                        AppUserId = firstUser.Id,
                        BookId = firstBook.Id,
                        BorrowedOnUtc = DateTime.UtcNow.AddDays(-3),
                        IsReturned = false,
                        ReturnedOnUtc = null
                    });
                    firstBook.NumberOfCopies -= 1;
                }

                if (secondUser != null && secondBook != null && secondBook.NumberOfCopies > 0)
                {
                    borrowings.Add(new Borrowing
                    {
                        AppUserId = secondUser.Id,
                        BookId = secondBook.Id,
                        BorrowedOnUtc = DateTime.UtcNow.AddDays(-1),
                        IsReturned = false,
                        ReturnedOnUtc = null
                    });
                    secondBook.NumberOfCopies -= 1;
                }

                if (borrowings.Any())
                {
                    context.Borrowings.AddRange(borrowings);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}