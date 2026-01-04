using System.Text.Json;
using ShoppingList.Models;
using ShoppingList.Views;

namespace ShoppingList
{
    public partial class MainPage : ContentPage
    {
        private List<Product> _products = new List<Product>();
        private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "shopping_list.json");

        public MainPage()
        {
            InitializeComponent();

            PickerUnit.ItemsSource = new List<string> { "szt.", "kg", "l", "g", "opak." };
            PickerUnit.SelectedIndex = 0;

            LoadDataFromFile();
        }

        private void AddProduct_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputName.Text))
            {
                DisplayAlert("Błąd", "Nazwa produktu nie może być pusta!", "OK");
                return;
            }

            double.TryParse(InputQuantity.Text, out double quantity);

            _products.Add(new Product
            {
                Name = InputName.Text.Trim(),
                Quantity = quantity <= 0 ? 1 : quantity,
                Unit = PickerUnit.SelectedItem?.ToString() ?? "szt.",
                IsBought = false
            });

            InputName.Text = string.Empty;
            InputQuantity.Text = "1";
            PickerUnit.SelectedIndex = 0;

            AktualizujStan();
        }

        private void AktualizujStan()
        {
            ProductsListContainer.Children.Clear();

            var sortedList = _products.OrderBy(p => p.IsBought).ThenBy(p => p.Name).ToList();

            foreach (var product in sortedList)
            {
                var productView = new ProductView(product);

                productView.DataChanged += (s, e) => AktualizujStan();
                productView.DeleteProduct += (s, p) => { _products.Remove(p); AktualizujStan(); };

                ProductsListContainer.Children.Add(productView);
            }

            SaveDataToFile();
        }

        private void SaveDataToFile()
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(_products);
                File.WriteAllText(_filePath, jsonString);
            }
            catch (Exception ex)
            {
                DisplayAlert("Błąd zapisu", ex.Message, "OK");
            }
        }

        private void LoadDataFromFile()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string jsonString = File.ReadAllText(_filePath);
                    _products = JsonSerializer.Deserialize<List<Product>>(jsonString) ?? new List<Product>();

                    var sortedList = _products.OrderBy(p => p.IsBought).ThenBy(p => p.Name).ToList();
                    foreach (var product in sortedList)
                    {
                        var productView = new ProductView(product);
                        productView.DataChanged += (s, e) => AktualizujStan();
                        productView.DeleteProduct += (s, p) => { _products.Remove(p); AktualizujStan(); };
                        ProductsListContainer.Children.Add(productView);
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("Błąd odczytu", ex.Message, "OK");
            }
        }
    }
}
