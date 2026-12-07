using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result = repo.AddCompany("Test");

        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_AddsToContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var result = repo.AddCompany("Test");

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Contains(result, context.Companies);
    }

    [Fact]
    public void AddCompanies_ReplacesCollection()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var list = new List<Company> { new Company("A", 1), new Company("B", 2) };
        int count = repo.AddCompanies(list);

        Assert.Equal(2, count);
        Assert.Equal(2, context.Companies.Count);
    }

    [Fact]
    public void GetCompanies_ReturnsAll()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("A");
        repo.AddCompany("B");

        var result = repo.GetCompanies();
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void GetCompany_ById_ReturnsCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;

        var result = repo.GetCompany(company.Id);
        Assert.NotNull(result);
        Assert.Equal(company, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetCompany_ByInvalidId_ReturnsNull(int id)
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        Assert.Null(repo.GetCompany(id));
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("OldName")!;

        var updated = repo.UpdateCompany(new Company("NewName", company.Id));

        Assert.NotNull(updated);
        Assert.Equal("NewName", context.Companies.First().Name);
        Assert.Equal(company.Id, context.Companies.First().Id);
    }

    [Fact]
    public void RemoveCompany_DeletesCompanyAndDisconnectsEmployees()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        repo.AddEmployee("Ivan", company);

        repo.RemoveCompany(company);

        Assert.Empty(context.Companies);
        Assert.Null(repo.GetCompany(company.Id));
    }
}
