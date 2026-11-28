using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using Microsoft.Extensions.Logging;
using VetClinic.Contracts.Models;

namespace VetClinic.Wpf;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MainWindow> _logger;

    // Коллекции для всех таблиц
    private readonly ObservableCollection<PetDto> _pets = new();
    private readonly ObservableCollection<OwnerDto> _owners = new();
    private readonly ObservableCollection<PetVaccinationDto> _pv = new();
    private readonly ObservableCollection<VetDto> _vets = new();
    private readonly ObservableCollection<ServiceDto> _services = new();
    private readonly ObservableCollection<BreedDto> _breeds = new();
    private readonly ObservableCollection<VaccinationDto> _vaccinations = new();
    private readonly ObservableCollection<AppointmentDto> _appointments = new();

    // Переменные для мониторинга
    private Stopwatch _sw = new();
    private string _currentAction = string.Empty;

    public MainWindow(ILogger<MainWindow> logger)
    {
        InitializeComponent();
        _logger = logger;
        _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5218/") };
        
        // Привязка данных к таблицам
        PetsGrid.ItemsSource = _pets;
        OwnersGrid.ItemsSource = _owners;
        PvGrid.ItemsSource = _pv;
        VetsGrid.ItemsSource = _vets;
        ServicesGrid.ItemsSource = _services;
        BreedsGrid.ItemsSource = _breeds;
        VaccinationsGrid.ItemsSource = _vaccinations;
        AppointmentsGrid.ItemsSource = _appointments;

        // Асинхронный прогрев при старте
        _ = WarmUpAsync();
    }

    private async Task WarmUpAsync()
    {
        try
        {
            await _httpClient.GetAsync("api/pets");
        }
        catch { /* Игнорируем ошибки прогрева */ }
    }

    // ==========================================
    // ЛОГИРОВАНИЕ И МОНИТОРИНГ
    // ==========================================
    private void StartMonitoring(string actionName)
    {
        _currentAction = actionName;
        _sw = Stopwatch.StartNew();
    }

    private void StopMonitoring()
    {
        _sw.Stop();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        
        long currentMemBytes = GC.GetTotalMemory(true);
        double totalMb = currentMemBytes / 1024.0 / 1024.0;

        // Логируем через ILogger
        _logger.LogInformation("Операция: {Action} | Время: {Time} мс | Память: {Memory:0.0} МБ", 
            _currentAction, _sw.ElapsedMilliseconds, totalMb);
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
            var res = await _httpClient.GetFromJsonAsync<List<PetDto>>("api/pets");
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
            var newPet = new CreatePetDto
            {
                Name = TxtPetName.Text,
                Weight = decimal.TryParse(TxtPetWeight.Text, out var w) ? w : null,
                OwnerId = int.TryParse(TxtPetOwnerId.Text, out var o) ? o : 1,
                BreedId = int.TryParse(TxtPetBreedId.Text, out var b) ? b : null,
                BirthDate = DpPetBirthDate.SelectedDate.HasValue ? DateOnly.FromDateTime(DpPetBirthDate.SelectedDate.Value) : null
            };
            
            var res = await _httpClient.PostAsJsonAsync("api/pets", newPet);
            if (res.IsSuccessStatusCode) BtnLoadPets_Click(sender, e);
            else MessageBox.Show(await res.Content.ReadAsStringAsync());
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnDeletePet_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Удаление питомца");
        try
        {
            var selectedPet = PetsGrid.SelectedItem as PetDto;
            if (selectedPet == null) { MessageBox.Show("Выберите питомца!"); return; }

            if (MessageBox.Show($"Удалить {selectedPet.Name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var response = await _httpClient.DeleteAsync($"api/pets/{selectedPet.Id}");
                if (response.IsSuccessStatusCode) BtnLoadPets_Click(sender, e);
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnUpdateWeight_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Обновление веса");
        try
        {
            var selectedPet = PetsGrid.SelectedItem as PetDto;
            if (selectedPet == null) { MessageBox.Show("Выберите питомца!"); return; }
            if (!decimal.TryParse(TxtEditWeight.Text, out decimal newWeight)) { MessageBox.Show("Введите число!"); return; }

            var updateDto = new UpdatePetWeightDto { Weight = newWeight };
            var response = await _httpClient.PutAsJsonAsync($"api/pets/{selectedPet.Id}/weight", updateDto);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Вес обновлен!");
                TxtEditWeight.Text = string.Empty;
                BtnLoadPets_Click(sender, e);
            }
            else MessageBox.Show(await response.Content.ReadAsStringAsync());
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
            var res = await _httpClient.GetFromJsonAsync<List<OwnerDto>>("api/owners");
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
            var newOwner = new CreateOwnerDto
            {
                FullName = TxtOwnerFullName.Text,
                Address = TxtOwnerAddress.Text,
                Email = TxtOwnerEmail.Text,
                Phone = TxtOwnerPhone.Text
            };
            var res = await _httpClient.PostAsJsonAsync("api/owners", newOwner);
            if (res.IsSuccessStatusCode) BtnLoadOwners_Click(sender, e);
            else MessageBox.Show(await res.Content.ReadAsStringAsync());
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    // ==========================================
    // 3. ПРИВИВКИ
    // ==========================================
    private async void BtnLoadPv_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка прививок");
        try
        {
            _pv.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<PetVaccinationDto>>("api/petvaccinations");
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

            var newPv = new CreatePetVaccinationDto
            {
                PetId = pId,
                VaccinationId = vId,
                AdministeredAt = DateOnly.FromDateTime(DpPvDate.SelectedDate.Value)
            };

            var res = await _httpClient.PostAsJsonAsync("api/petvaccinations", newPv);
            if (res.IsSuccessStatusCode) BtnLoadPv_Click(sender, e);
            else MessageBox.Show(await res.Content.ReadAsStringAsync());
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnDeletePv_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Удаление прививки");
        try
        {
            var selectedPv = PvGrid.SelectedItem as PetVaccinationDto;
            if (selectedPv == null) { MessageBox.Show("Выберите прививку!"); return; }

            if (MessageBox.Show($"Удалить запись №{selectedPv.Id}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var response = await _httpClient.DeleteAsync($"api/petvaccinations/{selectedPv.Id}");
                if (response.IsSuccessStatusCode) BtnLoadPv_Click(sender, e);
                else MessageBox.Show(await response.Content.ReadAsStringAsync());
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    // ==========================================
    // 4. ЗАПИСИ НА ПРИЕМ
    // ==========================================
    private async void BtnLoadAppointments_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка приёмов");
        try
        {
            _appointments.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<AppointmentDto>>("api/appointments");
            if (res != null) foreach (var i in res) _appointments.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    private async void BtnAddAppointment_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Создание приёма");
        try
        {
            if (!int.TryParse(TxtAppPetId.Text, out int petId) || !int.TryParse(TxtAppVetId.Text, out int vetId) || !DpAppDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Заполните ID питомца, ID врача и дату.");
                return;
            }

            var newApp = new CreateAppointmentDto
            {
                PetId = petId,
                VetId = vetId,
                ScheduledAt = DpAppDate.SelectedDate.Value
            };

            var res = await _httpClient.PostAsJsonAsync("api/appointments", newApp);
            if (res.IsSuccessStatusCode) BtnLoadAppointments_Click(sender, e);
            else MessageBox.Show(await res.Content.ReadAsStringAsync());
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }

    // ==========================================
    // 5. СПРАВОЧНИКИ
    // ==========================================
    private async void BtnLoadVets_Click(object sender, RoutedEventArgs e)
    {
        StartMonitoring("Загрузка врачей");
        try
        {
            _vets.Clear();
            var res = await _httpClient.GetFromJsonAsync<List<VetDto>>("api/vets");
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
            var res = await _httpClient.GetFromJsonAsync<List<ServiceDto>>("api/services");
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
            var res = await _httpClient.GetFromJsonAsync<List<BreedDto>>("api/breeds");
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
            var res = await _httpClient.GetFromJsonAsync<List<VaccinationDto>>("api/vaccinations");
            if (res != null) foreach (var i in res) _vaccinations.Add(i);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        finally { StopMonitoring(); }
    }
}