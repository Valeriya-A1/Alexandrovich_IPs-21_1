using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu()
    {
        _repo = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");
            switch (choice)
            {
                case 1: CompaniesMenu(); break;
                case 2: EmployeesMenu(); break;
                case 3: ViewData(); break;
                case 4: ClearData(); break;
                case 5: return;
                default: ViewUtils.PrintError("Неверный пункт."); Pause(); break;
            }
        }
    }

    private void CompaniesMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");
            switch (choice)
            {
                case 1:
                    var name = ConsoleInput.ReadString("Название компании: ");
                    if (!string.IsNullOrWhiteSpace(name)) { _repo.AddCompany(name); ViewUtils.PrintMessage("Компания добавлена."); }
                    else ViewUtils.PrintError("Название не может быть пустым.");
                    Pause(); break;
                case 2:
                    var companies = _repo.GetCompanies().ToList();
                    if (companies.Count == 0) ViewUtils.PrintMessage("Список пуст.");
                    else foreach (var c in companies) ViewUtils.PrintCompanyInfo(c);
                    Pause(); break;
                case 3:
                    int id = ConsoleInput.ReadInt("ID компании: ");
                    var comp = _repo.GetCompany(id);
                    if (comp != null) { var newName = ConsoleInput.ReadString("Новое название: "); _repo.UpdateCompany(new Company(newName, comp.Id)); ViewUtils.PrintMessage("Обновлено."); }
                    else ViewUtils.PrintError("Не найдено.");
                    Pause(); break;
                case 4:
                    int delId = ConsoleInput.ReadInt("ID компании: ");
                    var delComp = _repo.GetCompany(delId);
                    if (delComp != null && ConsoleInput.Confirm("Подтвердите удаление (у/п): ")) { _repo.RemoveCompany(delComp); ViewUtils.PrintMessage("Удалено."); }
                    Pause(); break;
                case 5: return;
            }
        }
    }

    private void EmployeesMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");
            switch (choice)
            {
                case 1:
                    int cid = ConsoleInput.ReadInt("ID компании: ");
                    if (_repo.GetCompany(cid) != null) { var empName = ConsoleInput.ReadString("Имя: "); _repo.AddEmployee(empName, cid); ViewUtils.PrintMessage("Добавлен."); }
                    else ViewUtils.PrintError("Компания не найдена.");
                    Pause(); break;
                case 2:
                    int viewId = ConsoleInput.ReadInt("ID компании: ");
                    var comp = _repo.GetCompany(viewId);
                    if (comp != null) { foreach (var e in comp.Employees) ViewUtils.PrintEmployeeInfo(e); }
                    else ViewUtils.PrintError("Не найдено.");
                    Pause(); break;
                case 3:
                    int upCid = ConsoleInput.ReadInt("ID компании: ");
                    int upEid = ConsoleInput.ReadInt("ID сотрудника: ");
                    var upComp = _repo.GetCompany(upCid);
                    var emp = _repo.GetEmployee(upEid, upCid);
                    if (upComp != null && emp != null) { var n = ConsoleInput.ReadString("Новое имя: "); _repo.UpdateEmployee(new Employee(n, emp.Id, upComp), upComp); ViewUtils.PrintMessage("Обновлено."); }
                    else ViewUtils.PrintError("Не найдено.");
                    Pause(); break;
                case 4:
                    int rCid = ConsoleInput.ReadInt("ID компании: ");
                    int rEid = ConsoleInput.ReadInt("ID сотрудника: ");
                    var rComp = _repo.GetCompany(rCid);
                    var empToDel = _repo.GetEmployee(rEid, rCid);
                    if (rComp != null && empToDel != null && ConsoleInput.Confirm("Подтвердите (у/п): ")) { _repo.RemoveEmployee(empToDel, rComp); ViewUtils.PrintMessage("Удален."); }
                    Pause(); break;
                case 5: return;
            }
        }
    }

    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");
        ViewUtils.PrintSeparator();

        foreach (var c in companies)
        {
            ViewUtils.PrintCompanyInfo(c);
            foreach (var e in c.Employees) ViewUtils.PrintEmployeeInfo(e);
            Console.WriteLine();
        }
        Pause();
    }

    private void ClearData()
    {
        if (ConsoleInput.Confirm("Вы уверены, что хотите удалить все данные? (у/п): "))
        {
            _repo.Context.Companies.Clear();
            ViewUtils.PrintMessage("Все данные очищены.");
        }
        else ViewUtils.PrintMessage("Действие отменено.");
        Pause();
    }

    private void Pause()
    {
        Console.WriteLine("\nНажмите Enter...");
        Console.ReadLine();
    }
}
