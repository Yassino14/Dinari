using Dinari.Data;
using Dinari.DTOs;
using Dinari.Models;
using Dinari.Repositories;
using Dinari.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dinari.Tests;

public class BudgetCategoryServiceTests
{
    private static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CrudLifecycle_ShouldCreateReadUpdateAndDeleteBudgetCategory()
    {
        using var context = CreateInMemoryDbContext();
        var repo = new BudgetCategoryRepository(context);
        var service = new BudgetCategoryService(repo);

        // Create
        var createDto = new BudgetCategoryWriteDto
        {
            Name = "Cafés & Sorties",
            Description = "Budget mensuel pour cafés et restaurants",
            MonthlyLimitTnd = 180.500m,
            Category = TransactionCategory.DiningOut
        };

        var (created, createError) = await service.AddAsync(createDto);
        Assert.Null(createError);
        Assert.NotNull(created);
        Assert.Equal("Cafés & Sorties", created!.Name);
        Assert.Equal(180.500m, created.MonthlyLimitTnd);

        // Read All & ById
        var all = (await service.GetAllAsync()).ToList();
        Assert.Single(all);

        var fetched = await service.GetByIdAsync(created.Id);
        Assert.NotNull(fetched);
        Assert.Equal(TransactionCategory.DiningOut, fetched!.Category);

        // Update
        var updateDto = new BudgetCategoryWriteDto
        {
            Name = "Cafés & Pâtisseries",
            Description = "Plafond ajusté",
            MonthlyLimitTnd = 150.000m,
            Category = TransactionCategory.DiningOut
        };

        var (found, updateError) = await service.UpdateAsync(created.Id, updateDto);
        Assert.True(found);
        Assert.Null(updateError);

        var updated = await service.GetByIdAsync(created.Id);
        Assert.Equal("Cafés & Pâtisseries", updated!.Name);
        Assert.Equal(150.000m, updated.MonthlyLimitTnd);

        // Delete
        bool deleted = await service.DeleteAsync(created.Id);
        Assert.True(deleted);
        Assert.Empty(await service.GetAllAsync());
    }

    [Fact]
    public async Task AddAsync_DuplicateName_ShouldReturnError()
    {
        using var context = CreateInMemoryDbContext();
        var repo = new BudgetCategoryRepository(context);
        var service = new BudgetCategoryService(repo);

        var dto = new BudgetCategoryWriteDto
        {
            Name = "Transport",
            MonthlyLimitTnd = 200.000m,
            Category = TransactionCategory.Transport
        };

        var (first, err1) = await service.AddAsync(dto);
        Assert.NotNull(first);
        Assert.Null(err1);

        var (second, err2) = await service.AddAsync(dto);
        Assert.Null(second);
        Assert.NotNull(err2);
    }
}
