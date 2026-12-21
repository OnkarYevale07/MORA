using Mora.Application;
using Mora.Domain.Common;
using Mora.Infrastructure.Persistence;

namespace Mora.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void Domain_Should_Not_Reference_Application_Infrastructure_Or_Api()
    {
        var domainAssembly = typeof(BaseEntity).Assembly;
        var referencedAssemblies = domainAssembly.GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.DoesNotContain("Application", referencedAssemblies);
        Assert.DoesNotContain("Infrastructure", referencedAssemblies);
        Assert.DoesNotContain("API", referencedAssemblies);
        Assert.DoesNotContain("MediatR", referencedAssemblies);
        Assert.DoesNotContain("Microsoft.EntityFrameworkCore", referencedAssemblies);
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Or_Api()
    {
        var applicationAssembly = typeof(DependencyInjection).Assembly;
        var referencedAssemblies = applicationAssembly.GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.DoesNotContain("Infrastructure", referencedAssemblies);
        Assert.DoesNotContain("API", referencedAssemblies);
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_Api()
    {
        var infrastructureAssembly = typeof(ApplicationDbContext).Assembly;
        var referencedAssemblies = infrastructureAssembly.GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.DoesNotContain("API", referencedAssemblies);
    }
}
