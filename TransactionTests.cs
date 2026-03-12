
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransactionsIngest.Entities;
using TransactionsIngest.Models;
using TransactionsIngest.Services;
using Xunit;

public class TransactionTests
{
    [Fact]
    public async Task Should_Insert_Transaction()
    {
        var db = TestDbFactory.Create();

        var snapshot = new List<TransactionDto>
        {
            new TransactionDto
            {
                TransactionId="TX3",
                CardNumber="1234567812341111",
                LocationCode="LOC",
                ProductName="Coffee",
                Amount=5,
                Timestamp=DateTime.UtcNow
            }
        };

        var provider = new FakeProvider(snapshot);

        var service = new TransactionIngestionService(db, provider);

        await service.Run();

        Assert.Equal(1, db.Transactions.Count());
    }

    [Fact]
    public async Task Should_Revoke_Missing_Transactions()
    {
        var db = TestDbFactory.Create();

        db.Transactions.Add(new Transaction
        {
            TransactionId = "TX1",
            Status = "Active",
            TransactionTime = DateTime.UtcNow
        });

        db.SaveChanges();

        var snapshot = new List<TransactionDto>();

        var provider = new FakeProvider(snapshot);

        var service = new TransactionIngestionService(db, provider);

        await service.Run();

        Assert.Equal("Revoked", db.Transactions.First().Status);
    }

    [Fact]
    public async Task Should_Update_Transaction_When_Amount_Changes()
    {
        var db = TestDbFactory.Create();

        db.Transactions.Add(new Transaction
        {
            TransactionId = "TX1",
            ProductName = "Coffee",
            LocationCode = "LOC1",
            Amount = 5
        });

        db.SaveChanges();

        var snapshot = new List<TransactionDto>
    {
        new TransactionDto
        {
            TransactionId="TX1",
            ProductName="Coffee",
            LocationCode="LOC1",
            Amount=10,
            Timestamp=DateTime.UtcNow
        }
    };

        var provider = new FakeProvider(snapshot);

        var service = new TransactionIngestionService(db, provider);

        await service.Run();

        Assert.Equal(10, db.Transactions.First().Amount);
        Assert.Single(db.TransactionAudits);
    }

    [Fact]
    public async Task Running_Twice_Should_Not_Create_Duplicate_Audits()
    {
        var db = TestDbFactory.Create();

        var snapshot = new List<TransactionDto>
    {
        new TransactionDto
        {
            TransactionId="TX1",
            ProductName="Coffee",
            LocationCode="LOC1",
            Amount=5,
            Timestamp=DateTime.UtcNow,
            CardNumber="1234567812341111"
        }
    };

        var provider = new FakeProvider(snapshot);

        var service = new TransactionIngestionService(db, provider);

        await service.Run();
        await service.Run();

        Assert.Empty(db.TransactionAudits);
    }
}

public class FakeProvider : SnapshotProvider
{
    private readonly List<TransactionDto> _data;

    public FakeProvider(List<TransactionDto> data) : base(null)
    {
        _data = data;
    }

    public override Task<List<TransactionDto>> GetSnapshot()
    {
        return Task.FromResult(_data);
    }
}
