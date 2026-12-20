using Repositories;
using Tests.Shared;

namespace IntegrationTests
{
    [Collection(IntegrationCollection.Name)]
    public class CategoriesRepositoryTests
    {
        private readonly TestDatabase database;
        private readonly TestData data;

        public CategoriesRepositoryTests(IntegrationFixture fixture)
        {
            database = fixture.Database;
            data = new TestData(database);
        }

        // The columns have a fixed length, so text comes back from the database padded with spaces.
        [Fact]
        public async Task GetCategories_ReturnsEveryCategory()
        {
            var first = await data.AddCategory();
            var second = await data.AddCategory();

            await using var context = database.CreateContext();
            var names = (await new CategoriesRepository(context).GetCategories()).Select(c => c.CategoryName.TrimEnd()).ToList();

            Assert.Contains(first.CategoryName, names);
            Assert.Contains(second.CategoryName, names);
        }
    }
}
