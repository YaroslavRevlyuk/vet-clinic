using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using VetClinic.Infrastructure.Models;

namespace VetClinic.Wpf;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient;
    
    // Коллекции для всех таблиц
    private readonly ObservableCollection<Pet> _pets = new();
    private readonly ObservableCollection<Owner> _owners = new();
    private readonly ObservableCollection<PetVaccination> _pv = new();
    private readonly ObservableCollection<Vet> _vets = new();
    private readonly ObservableCollection<Service> _services = new();
    private readonly ObservableCollection<Breed> _breeds = new();
    private readonly ObservableCollection<Vaccination> _vaccinations = new();

    // Переменные для таймера
    private long _memBefore;
    private Stopwatch _sw = new();

    public MainWindow()
    {
        InitializeComponent();
        _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5218/") };
        
        // Привязка данных к таблицам
        PetsGrid.ItemsSource = _pets;
        OwnersGrid.ItemsSource = _owners;
        PvGrid.ItemsSource = _pv;
        VetsGrid.ItemsSource = _vets;
        ServicesGrid.ItemsSource = _services;
        BreedsGrid.ItemsSource = _breeds;
        VaccinationsGrid.ItemsSource = _vaccinations;
    }

    // ==========================================
    // ХЕЛПЕРЫ ДЛЯ МОНИТОРИНГА
    // ==========================================
    private void StartMonitoring(string actionName)
    {
        TxtStatus.Text = $"Выполняется: {actionName}...";
        _sw = Stopwatch.StartNew();
    }

    private void StopMonitoring()
    {
        _sw.Stop();

        // Принудительно заставляем сборщик мусора убраться (чтобы цифры были честными)
        GC.Collect();
        GC.WaitForPendingFinalizers();

        long currentMemBytes = GC.GetTotalMemory(true); // true = заставить GC почистить память перед замером
        double totalMb = currentMemBytes / 1024.0 / 1024.0;

        TxtStatus.Text = $"Время: {_sw.ElapsedMilliseconds} мс | Текущая память: {totalMb:0.0} МБ";
    }

    // ==========================================
    // 1. ПИТОМЦЫ
    // ==========================================
    private async void BtnLoadPets_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка питомцев");
        try
        {
            _pets.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<Pet>>("api/pets");
            if (res != null) foreach (var i in res) _pets.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnAddPet_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Добавление питомца");
        try
        {
            var newPet = new Pet
            {
                Name = TxtPetName.Text,
                Weight = decimal.TryParse(TxtPetWeight.Text, out var w) ? w : null,
                OwnerId = int.TryParse(TxtPetOwnerId.Text, out var o) ? o : 1,
                BreedId = int.TryParse(TxtPetBreedId.Text, out var b) ? b : null,
                BirthDate = DpPetBirthDate.SelectedDate.HasValue ? DateOnly.FromDateTime(DpPetBirthDate.SelectedDate.Value) : null
            };
            var res = await _httpClient.PostAsJsonAsync("api/pets", newPet);
            if (res.IsSuccessStatusCode)
            {
                // Обновляем список (таймер продолжает идти)
                _pets.Clear();
                var loadRes = await _httpClient.GetFromJsonAsync<List<Pet>>("api/pets");
                if (loadRes != null) foreach (var i in loadRes) _pets.Add(i);
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    // ==========================================
    // 2. ВЛАДЕЛЬЦЫ
    // ==========================================
    private async void BtnLoadOwners_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка владельцев");
        try
        {
            _owners.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<Owner>>("api/owners");
            if (res != null) foreach (var i in res) _owners.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnAddOwner_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Добавление владельца");
        try
        {
            var newOwner = new Owner
            {
                FullName = TxtOwnerFullName.Text,
                Address = TxtOwnerAddress.Text,
                Email = TxtOwnerEmail.Text,
                Phone = TxtOwnerPhone.Text
            };
            var res = await _httpClient.PostAsJsonAsync("api/owners", newOwner);
            if (res.IsSuccessStatusCode)
            {
                _owners.Clear();
                var loadRes = await _httpClient.GetFromJsonAsync<List<Owner>>("api/owners");
                if (loadRes != null) foreach (var i in loadRes) _owners.Add(i);
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    // ==========================================
    // 3. ПРИВИВКИ (ФАКТЫ)
    // ==========================================
    private async void BtnLoadPv_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка прививок");
        try
        {
            _pv.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<PetVaccination>>("api/petvaccinations");
            if (res != null) foreach (var i in res) _pv.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnAddPv_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Добавление прививки");
        try
        {
            if (!int.TryParse(TxtPvPetId.Text, out int pId) || !int.TryParse(TxtPvVacId.Text, out int vId) || !DpPvDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Заполните ID питомца, ID вакцины и дату.");
                return;
            }

            var newPv = new PetVaccination
            {
                PetId = pId,
                VaccinationId = vId,
                AdministeredAt = DateOnly.FromDateTime(DpPvDate.SelectedDate.Value)
                // ExpiresAt рассчитается на сервере!
            };

            var res = await _httpClient.PostAsJsonAsync("api/petvaccinations", newPv);
            if (res.IsSuccessStatusCode)
            {
                _pv.Clear();
                var loadRes = await _httpClient.GetFromJsonAsync<List<PetVaccination>>("api/petvaccinations");
                if (loadRes != null) foreach (var i in loadRes) _pv.Add(i);
            }
            else
            {
                MessageBox.Show(await res.Content.ReadAsStringAsync());
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    // ==========================================
    // 4. СПРАВОЧНИКИ (Врачи, Услуги, Породы, Вакцины)
    // ==========================================
    private async void BtnLoadVets_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка врачей");
        try
        {
            _vets.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<Vet>>("api/vets");
            if (res != null) foreach (var i in res) _vets.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnLoadServices_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка услуг");
        try
        {
            _services.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<Service>>("api/services");
            if (res != null) foreach (var i in res) _services.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnLoadBreeds_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка пород");
        try
        {
            _breeds.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<Breed>>("api/breeds");
            if (res != null) foreach (var i in res) _breeds.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnLoadVaccinations_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка вакцин");
        try
        {
            _vaccinations.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<Vaccination>>("api/vaccinations");
            if (res != null) foreach (var i in res) _vaccinations.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnDeletePet_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Удаление питомца");
        try
        {
            // Берем выбранную строку из таблицы
            var selectedPet = PetsGrid.SelectedItem as Pet;
            if (selectedPet == null)
            {
                MessageBox.Show("Выберите питомца в таблице!");
                return;
            }

            var result = MessageBox.Show($"Удалить питомца {selectedPet.Name}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                var response = await _httpClient.DeleteAsync($"api/pets/{selectedPet.Id}");
                if (response.IsSuccessStatusCode)
                {
                    BtnLoadPets_Click(sender, e); // Обновляем таблицу
                }
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    // Удаление прививки
    private async void BtnDeletePv_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Удаление прививки");
        try
        {
            // 1. Проверяем, что выбрано
            var selectedPv = PvGrid.SelectedItem as PetVaccination;
            if (selectedPv == null)
            {
                MessageBox.Show("ОШИБКА: Вы не выбрали строку в таблице прививок!");
                return;
            }

            MessageBox.Show($"Выбрана прививка с ID = {selectedPv.Id}. Отправляем на сервер...");

            // 2. Отправляем удаление
            var response = await _httpClient.DeleteAsync($"api/petvaccinations/{selectedPv.Id}");

            // 3. Смотрим, что ответил сервер
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("УСПЕХ: Сервер удалил запись!");
                BtnLoadPv_Click(sender, e); // Обновляем таблицу
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"ОШИБКА СЕРВЕРА ({response.StatusCode}):\n{error}");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"ИСКЛЮЧЕНИЕ В КОДЕ:\n{ex.Message}");
        }
        finally { StopMonitoring(); }
    }

}