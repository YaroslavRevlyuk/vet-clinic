using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using VetClinic.Infrastructure.Models;

namespace VetClinic.Wpf;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient;
    private readonly ObservableCollection<Pet> _pets = new();

    public MainWindow()
    {
        InitializeComponent();
        
        _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5218/") };
        PetsGrid.ItemsSource = _pets;
    }

    private async void BtnLoadPets_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            BtnLoadPets.IsEnabled = false;
            _pets.Clear();

            // Загружаем полные объекты Pet из API
            var response = await _httpClient.GetFromJsonAsync<List<Pet>>("api/pets");

            if (response != null)
            {
                foreach (var pet in response)
                {
                    _pets.Add(pet);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            BtnLoadPets.IsEnabled = true;
        }
    }
}