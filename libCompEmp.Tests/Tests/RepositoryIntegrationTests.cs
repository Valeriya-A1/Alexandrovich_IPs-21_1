using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_Integration()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        var c1 = repo.AddCompany("Company1")!;
        var c2 = repo.AddCompany("Company2")!;

        repo.AddEmployee("Emp1", c1);
        repo.AddEmployee("Emp2", c2);

        // Assert
        Assert.Equal(2, context.Companies.Count);
        Assert.Single(c1.Employees);
        Assert.Single(c2.Employees);
        Assert.Equal(c1, repo.GetCompany(c1.Id));
        Assert.NotNull(repo.GetEmployee(1, c1.Id));
        Assert.Equal(1, repo.GetEmployees(c1).Count());
    }

    [Fact]
    public void RemoveCompany_RemovesAssociatedEmployees()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}
