using System.IO;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Xunit;

namespace VetClinic.UiTests;

public class MainWindowUiTests : IDisposable
{
    private readonly Application _app;
    private readonly UIA3Automation _automation;
    private readonly Window _mainWindow;

    public MainWindowUiTests()
    {
        // Находим собранный exe-файл WPF-приложения
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var wpfExePath = Path.GetFullPath(Path.Combine(
            baseDir, @"..\..\..\..\..\src\VetClinic.Wpf\bin\Debug\net10.0-windows\VetClinic.Wpf.exe"));

        if (!File.Exists(wpfExePath))
            throw new FileNotFoundException($"Не найден exe-файл WPF по пути: {wpfExePath}. Сначала соберите проект.");

        _app = Application.Launch(wpfExePath);
        _automation = new UIA3Automation();
        _mainWindow = _app.GetMainWindow(_automation, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void MainWindow_OpensWithCorrectTitle_AndLoadsPets()
    {
        // Assert: проверяем заголовок окна
        Assert.Equal("Ветклиника - Администрирование", _mainWindow.Title);

        // Act: находим кнопку "Обновить список" на первой вкладке и нажимаем
        var btnLoadPets = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("BtnLoadPets"))?.AsButton();
        Assert.NotNull(btnLoadPets);
        btnLoadPets.Invoke();

        // Ждём загрузки данных по сети (до 5 секунд)
        var petsGrid = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("PetsGrid"))?.AsDataGridView();
        Assert.NotNull(petsGrid);

        Retry.WhileTrue(() => petsGrid.Rows.Length == 0, TimeSpan.FromSeconds(5));
        Assert.True(petsGrid.Rows.Length > 0, "Таблица питомцев должна содержать хотя бы одну строку после загрузки.");
    }

    [Fact]
    public void AddPet_FillsFieldsAndAddsRowToGrid()
    {
        // Arrange: находим поля ввода на вкладке "Питомцы"
        var txtName = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("TxtPetName"))?.AsTextBox();
        var txtWeight = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("TxtPetWeight"))?.AsTextBox();
        var txtOwnerId = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("TxtPetOwnerId"))?.AsTextBox();
        var btnAdd = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("BtnAddPet"))?.AsButton();
        var petsGrid = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("PetsGrid"))?.AsDataGridView();

        Assert.NotNull(txtName);
        Assert.NotNull(txtWeight);
        Assert.NotNull(txtOwnerId);
        Assert.NotNull(btnAdd);
        Assert.NotNull(petsGrid);

        string testPetName = $"ТестПёс_{Guid.NewGuid().ToString()[..4]}";

        // Act: вводим данные и жмём "Добавить"
        txtName.Enter(testPetName);
        txtWeight.Enter("15,5");
        txtOwnerId.Enter("1"); // Убедитесь, что в БД есть Owner с Id = 1
        btnAdd.Invoke();

        // Assert: ждём появления строки с именем нового питомца в таблице
        var added = Retry.WhileFalse(
            () => petsGrid.Rows.Any(r => r.Cells.Any(c => c.Value == testPetName)),
            TimeSpan.FromSeconds(5));

        Assert.True(added.Result, $"Питомец '{testPetName}' должен появиться в таблице после добавления.");
    }

    [Fact]
    public void SwitchToOwnersTab_AndLoadOwners_PopulatesGrid()
    {
        // Act: переключаемся на вкладку "Владельцы"
        var ownersTab = _mainWindow.FindFirstDescendant(cf => cf.ByName("Владельцы"))?.AsTabItem();
        Assert.NotNull(ownersTab);
        ownersTab.Select();

        var btnLoadOwners = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("BtnLoadOwners"))?.AsButton();
        Assert.NotNull(btnLoadOwners);
        btnLoadOwners.Invoke();

        var ownersGrid = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("OwnersGrid"))?.AsDataGridView();
        Assert.NotNull(ownersGrid);

        // Assert
        Retry.WhileTrue(() => ownersGrid.Rows.Length == 0, TimeSpan.FromSeconds(5));
        Assert.True(ownersGrid.Rows.Length > 0, "Таблица владельцев должна заполниться данными.");
    }

    [Fact]
    public void VaccinationsTab_LoadsRecords()
    {
        var tab = _mainWindow.FindFirstDescendant(cf => cf.ByName("Прививки питомцев"))?.AsTabItem();
        Assert.NotNull(tab);
        tab.Select();

        var btnLoad = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("BtnLoadPv"))?.AsButton();
        var grid = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("PvGrid"))?.AsDataGridView();
        Assert.NotNull(btnLoad);
        Assert.NotNull(grid);

        btnLoad.Invoke();
        Retry.WhileTrue(() => grid.Rows.Length == 0, TimeSpan.FromSeconds(5));
        Assert.True(grid.Rows.Length > 0, "Таблица прививок должна загрузиться.");
    }

    [Fact]
    public void AppointmentsTab_LoadsQueue()
    {
        var tab = _mainWindow.FindFirstDescendant(cf => cf.ByName("Приёмы"))?.AsTabItem();
        Assert.NotNull(tab);
        tab.Select();

        var btnLoad = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("BtnLoadAppointments"))?.AsButton();
        var grid = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("AppointmentsGrid"))?.AsDataGridView();
        Assert.NotNull(btnLoad);
        Assert.NotNull(grid);

        btnLoad.Invoke();
        Retry.WhileTrue(() => grid.Rows.Length == 0, TimeSpan.FromSeconds(5));
        Assert.True(grid.Rows.Length > 0, "Очередь приёмов должна загрузиться.");
    }

    [Fact]
    public void DictionariesTab_LoadsAllFourTables()
    {
        var tab = _mainWindow.FindFirstDescendant(cf => cf.ByName("Справочники"))?.AsTabItem();
        Assert.NotNull(tab);
        tab.Select();

        // Нажимаем все 4 кнопки загрузки справочников
        var buttonIds = new[] { "BtnLoadVets", "BtnLoadServices", "BtnLoadBreeds", "BtnLoadVaccinations" };
        foreach (var id in buttonIds)
        {
            var btn = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId(id))?.AsButton();
            Assert.NotNull(btn);
            btn.Invoke();
        }

        // Проверяем, что таблицы врачей и услуг заполнились
        var vetsGrid = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("VetsGrid"))?.AsDataGridView();
        var servicesGrid = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("ServicesGrid"))?.AsDataGridView();
        Assert.NotNull(vetsGrid);
        Assert.NotNull(servicesGrid);

        Retry.WhileTrue(() => vetsGrid.Rows.Length == 0 || servicesGrid.Rows.Length == 0, TimeSpan.FromSeconds(5));
        Assert.True(vetsGrid.Rows.Length > 0, "Таблица врачей не заполнена.");
        Assert.True(servicesGrid.Rows.Length > 0, "Таблица услуг не заполнена.");
    }

    [Fact]
    public void PetsTab_UpdateWeight_UpdatesRowAndClosesMessageBox()
    {
        // Загружаем питомцев и выбираем первую строку
        var btnLoad = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("BtnLoadPets"))?.AsButton();
        var grid = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("PetsGrid"))?.AsDataGridView();
        Assert.NotNull(btnLoad);
        Assert.NotNull(grid);

        btnLoad.Invoke();
        Retry.WhileTrue(() => grid.Rows.Length == 0, TimeSpan.FromSeconds(5));
        Assert.True(grid.Rows.Length > 0);

        grid.Rows.First().Click();

        // Вводим новый вес и нажимаем "Сохранить вес"
        var txtEditWeight = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("TxtEditWeight"))?.AsTextBox();
        var btnUpdate = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("BtnUpdateWeight"))?.AsButton();
        Assert.NotNull(txtEditWeight);
        Assert.NotNull(btnUpdate);

        txtEditWeight.Enter("18,7");
        btnUpdate.Invoke();

        // Ждём появления модального окна MessageBox("Вес обновлен!") и нажимаем ОК
        var modalWindow = Retry.WhileNull(() => _mainWindow.ModalWindows.FirstOrDefault(), TimeSpan.FromSeconds(5)).Result;
        Assert.NotNull(modalWindow);

        var okButton = modalWindow.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button))?.AsButton();
        okButton?.Invoke();
        
        var updated = Retry.WhileFalse(
            () => grid.Rows.Any(r => r.Cells.Any(c => 
                c.Value != null && (c.Value.Contains("18,7") || c.Value.Contains("18.7")))),
            TimeSpan.FromSeconds(5));
        Assert.True(updated.Result, "Новый вес должен отобразиться в таблице питомцев.");
    }

    [Fact]
    public void AppointmentsTab_CreateWithEmptyFields_ShowsValidationMessageBox()
    {
        var tab = _mainWindow.FindFirstDescendant(cf => cf.ByName("Приёмы"))?.AsTabItem();
        Assert.NotNull(tab);
        tab.Select();

        // Оставляем поля пустыми и сразу жмём "Создать запись"
        var btnCreate = _mainWindow.FindFirstDescendant(cf => cf.ByAutomationId("BtnAddAppointment"))?.AsButton();
        Assert.NotNull(btnCreate);
        btnCreate.Invoke();

        // Проверяем, что появилось диалоговое окно предупреждения
        var modalWindow = Retry.WhileNull(() => _mainWindow.ModalWindows.FirstOrDefault(), TimeSpan.FromSeconds(3)).Result;
        Assert.NotNull(modalWindow);

        var messageLabel = modalWindow.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text))?.AsLabel();
        Assert.Contains("Заполните ID питомца", messageLabel?.Text ?? string.Empty);

        // Закрываем MessageBox
        var okButton = modalWindow.FindFirstDescendant(cf => cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button))?.AsButton();
        okButton?.Invoke();
    }

    public void Dispose()
    {
        _automation?.Dispose();
        if (_app != null && !_app.HasExited)
        {
            _app.Close();
        }
    }
}
