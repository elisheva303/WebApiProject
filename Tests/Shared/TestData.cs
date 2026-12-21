using Entities;

namespace Tests.Shared
{
    /// <summary>
    /// Adds rows straight to the test database, for data the API cannot create (categories, products).
    /// Names get a unique part, so tests that share the database do not see each other's rows.
    /// </summary>
    public sealed class TestData
    {
        private readonly TestDatabase database;

        public TestData(TestDatabase database)
        {
            this.database = database;
        }

        public static string Unique(string name) => $"{name}-{Guid.NewGuid():N}"[..Math.Min(name.Length + 13, 50)];

        public async Task<Category> AddCategory(string? name = null)
        {
            await using var context = database.CreateContext();
            var category = new Category { CategoryName = name ?? Unique("Category") };
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            return category;
        }

        public async Task<Product> AddProduct(int categoryId, int price, string? description = null, string? name = null)
        {
            await using var context = database.CreateContext();
            var product = new Product
            {
                CategoryId = categoryId,
                Price = price,
                ProductName = name ?? Unique("Product"),
                Description = description ?? "A product",
                ImageName = "image.png"
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            return product;
        }

        public async Task<User> AddUser()
        {
            await using var context = database.CreateContext();
            var user = new User
            {
                Email = $"{Guid.NewGuid():N}@test.com",
                Password = "Secret-Pw-1",
                FirstName = "Dana",
                LastName = "Levi"
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }
    }
}
