using Dinari.Data;
using Dinari.DTOs;
using Dinari.Models;
using Dinari.Repositories;
using Dinari.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dinari.Tests;

public class TransactionServiceTests
{
    private static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CrudLifecycle_ShouldAutoCategorizeDeduplicateUpdateAndDelete()
    {
        using var context = CreateInMemoryDbContext();
        var catService = new CategorizationService();
        var csvService = new CsvImportService(context, catService);
        var repo = new TransactionRepository(context);
        var service = new TransactionService(repo, catService, csvService);

        var writeDto = new TransactionWriteDto
        {
            Date = new DateTime(2026, 11, 15),
            Description = "Carrefour Market Courses",
            AmountTnd = 125.750m,
            Type = TransactionType.Expense,
            AutoCategorize = true
        };

        // Add
        var (created, addError) = await service.AddAsync(writeDto);
        Assert.Null(addError);
        Assert.NotNull(created);
        Assert.Equal(TransactionCategory.Groceries, created!.Category);
        Assert.True(created.IsAutoCategorized);

        // Duplicate detection via SHA-256
        var (duplicate, dupError) = await service.AddAsync(writeDto);
        Assert.Null(duplicate);
        Assert.NotNull(dupError);

        // Update
        var updateDto = new TransactionWriteDto
        {
            Date = new DateTime(2026, 11, 15),
            Description = "Pharmacie El Manar",
            AmountTnd = 48.200m,
            Type = TransactionType.Expense,
            AutoCategorize = true
        };

        var (found, updateError) = await service.UpdateAsync(created.Id, updateDto);
        Assert.True(found);
        Assert.Null(updateError);

        var updated = await service.GetByIdAsync(created.Id);
        Assert.Equal(TransactionCategory.Health, updated!.Category);
        Assert.Equal(48.200m, updated.AmountTnd);

        // Delete
        bool deleted = await service.DeleteAsync(created.Id);
        Assert.True(deleted);
        Assert.Empty(await service.GetAllAsync());
    }
}
