using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TransactionsIngest.Data;

public static class TestDbFactory
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
           .UseInMemoryDatabase(Guid.NewGuid().ToString()) // This requires the Microsoft.EntityFrameworkCore.InMemory package
           .ConfigureWarnings(b =>
               b.Ignore(InMemoryEventId.TransactionIgnoredWarning))
           .Options;

        return new AppDbContext(options);
    }
}
