using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mora.Application;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Queries;
using Mora.Application.Features.Catalog;
using Mora.Domain.Entities;
using Mora.Infrastructure.Persistence;

namespace Mora.Tests;

public sealed class GenericQueryAndFilterTests
{
    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        var dbName = $"GenericQueryTest_{Guid.NewGuid():N}";
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(o => o.UseInMemoryDatabase(dbName));
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddApplication();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task ApplyFilter_Should_Only_Filter_When_Condition_Is_True()
    {
        await using var sp = CreateProvider();
        var db = sp.GetRequiredService<ApplicationDbContext>();
        db.Brands.AddRange(
            new Brand { Name = "MORA Studio", Slug = "mora", Active = true },
            new Brand { Name = "Old Brand", Slug = "old", Active = false });
        await db.SaveChangesAsync();

        var all = await db.Brands.ApplyFilter(false, b => b.Active).ToListAsync();
        var activeOnly = await db.Brands.ApplyFilter(true, b => b.Active).ToListAsync();

        Assert.Equal(2, all.Count);
        Assert.Single(activeOnly);
    }

    [Fact]
    public async Task Generic_GetByIdQuery_And_GetSingleQuery_Should_Resolve_Via_MediatR()
    {
        await using var sp = CreateProvider();
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var brand = new Brand { Name = "Kanso Craft", Slug = "kanso-craft", Country = "Japan", Active = true };
        db.Brands.Add(brand);
        await db.SaveChangesAsync();

        var sender = sp.GetRequiredService<ISender>();

        var byId = await sender.Send(new GetByIdQuery<Brand, BrandResponse>(brand.Id, b => b.ToResponse()));
        Assert.Equal("Kanso Craft", byId.Name);

        var bySlug = await sender.Send(new GetSingleQuery<Brand, BrandResponse>(
            b => b.Slug == "kanso-craft",
            b => b.ToResponse(),
            "kanso-craft"));
        Assert.Equal(brand.Id, bySlug.Id);
    }
}
