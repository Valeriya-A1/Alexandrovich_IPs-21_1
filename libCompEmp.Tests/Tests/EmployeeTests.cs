using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("Test", 1);

        Assert.Null(repo.AddEmployee("Ivan", company));
    }

    [Fact]
    public void AddEmployee_ByCompany_AddsEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;

        var emp = repo.AddEmployee("Ivan", company);

        Assert.NotNull(emp);
        Assert.Equal(company.Id, emp.CompanyId);
        Assert.Equal(company, emp.Company);
        Assert.Contains(emp, company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_AddsEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;

        var emp = repo.AddEmployee("Petrov", company.Id);

        Assert.NotNull(emp);
        Assert.Equal(company.Id, emp.CompanyId);
        Assert.Contains(emp, company.Employees);
    }

    [Fact]
    public void AddEmployees_ReplacesCollection()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;

        var list = new List<Employee> { new Employee("A", 1, company.Id), new Employee("B", 2, company.Id) };
        int count = repo.AddEmployees(list, company);

        Assert.Equal(2, count);
        Assert.Equal(2, company.Employees.Count);
    }

    [Fact]
    public void GetEmployees_ReturnsAll()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        repo.AddEmployee("A", company);
        repo.AddEmployee("B", company);

        Assert.Equal(2, repo.GetEmployees(company).Count());
    }

    [Fact]
    public void GetEmployee_ById_ReturnsEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        var emp = repo.AddEmployee("Ivan", company)!;

        var result = repo.GetEmployee(emp.Id, company.Id);
        Assert.NotNull(result);
        Assert.Equal("Ivan", result.Name);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    public void GetEmployee_ByInvalidId_ReturnsNull(int empId, int compId)
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        Assert.Null(repo.GetEmployee(empId, compId));
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        var emp = repo.AddEmployee("Old", company)!;

        var updated = repo.UpdateEmployee(new Employee("New", emp.Id, company), company);

        Assert.NotNull(updated);
        Assert.Equal("New", company.Employees.First().Name);
        Assert.Equal(emp.Id, company.Employees.First().Id);
    }

    [Fact]
    public void RemoveEmployee_DeletesEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test")!;
        var emp = repo.AddEmployee("Ivan", company)!;

        repo.RemoveEmployee(emp, company);
        Assert.Empty(company.Employees);
    }
}
