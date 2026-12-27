using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using VeikalaUzskaite.Data;
using Avalonia.Media;
using VeikalaUzskaite.Models;
using System.Threading.Tasks;
using System.Globalization;


namespace VeikalaUzskaite;


public partial class MainWindow : Window
{
    private readonly User _user;
    private List<Product> _allProducts = new();
    
    public MainWindow() : this(new Admin("Administrators")){}
    public MainWindow(User user) 
    {
        _user = user;
        InitializeComponent();

        Title = $"Preču uzskaites sistēma - {_user.RoleName}";
        ApplyRole();
        
        try
        {
            Database.Initialize();
            LoadFilters();
            SortBox.SelectedIndex = 0;
            LoadProducts();
        }
        catch (Exception ex)
        {
            InfoText.Text = "Neizdevās atvērt datubāzi: " + ex.Message;
        }
    }

    private void ProductsGrid_LoadingRow(object? sender, DataGridRowEventArgs e)
    {
        if (e.Row.DataContext is not Product product) return;
        
        if (product.IsExpired)
            e.Row.Background = new SolidColorBrush(Colors. Red);
        else if (product.IsExpiringSoon)
            e.Row.Background = new SolidColorBrush(Colors. Orange);
        else if (product.IsLowStock)
            e.Row.Background = new SolidColorBrush(Colors.Yellow);
        else
            e.Row.Background = Brushes.Transparent;
        
    }

    private void ApplyFilters()
    {
        string text = SearchBox.Text?.Trim() ?? "";
        var category = CategoryFilter.SelectedItem as Category;
        var supplier = SupplierFilter.SelectedItem as Supplier;
        double? minPrice = ParsePrice(MinPriceBox.Text);
        double? maxPrice = ParsePrice(MaxPriceBox.Text);
        bool onlyExpiring = ExpiringCheck.IsChecked == true;
        bool onlyLowStock = LowStockCheck.IsChecked == true;
        bool descending = DescCheck.IsChecked == true;

        var filtered = _allProducts.Where(p =>
            (text == "" || p.Name.Contains(text, StringComparison.OrdinalIgnoreCase)) &&
            (category == null || category.Id == 0 || p.CategoryId == category.Id) &&
            (supplier == null || supplier.Id == 0 || p.SupplierId == supplier.Id) && 
            (!minPrice.HasValue || p.Price >= minPrice.Value) &&
            (!maxPrice.HasValue || p.Price <= maxPrice.Value) &&
            (!onlyExpiring || p.IsExpired || p.IsExpiringSoon) &&
            (!onlyLowStock || p.IsLowStock));
        
        IEnumerable<Product> sorted = SortBox.SelectedIndex switch
        {
            1 => descending ? filtered.OrderByDescending(p => p.Name, StringComparer.CurrentCultureIgnoreCase) 
                : filtered.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase),
            2 => descending ? filtered.OrderByDescending(p => p.Price) : filtered.OrderBy(p => p.Price),
            3 => descending ? filtered.OrderByDescending(p => p.Quantity) : filtered.OrderBy(p => p.Quantity),
            _ => descending ? filtered.OrderByDescending(p => p.Id) : filtered.OrderBy(p => p.Id)
        };
        
        var result = sorted.ToList();
        
        ProductsGrid.ItemsSource = result;

        InfoText.Text = result.Count == 0
            ? "Nekas netika atrasts."
            : $"Atrastas preces: {result.Count} no {_allProducts.Count}";
    }

    private void LoadFilters()
    {
        var categories = CategoryRepository.GetAll();
        categories.Insert(0, new Category{Id = 0, Name = "Visas kategorijas"});
        CategoryFilter.ItemsSource = categories;
        CategoryFilter.SelectedIndex = 0;
        
        var suppliers = SupplierRepository.GetAll();
        suppliers.Insert(0, new Supplier{Id = 0, Name = "Visi piegādātāji"});
        SupplierFilter.ItemsSource = suppliers;
        SupplierFilter.SelectedIndex = 0;
    }

    private void LoadProducts()
    {
        _allProducts = ProductRepository.GetAll();
        ApplyFilters();
    }
    
    private static double? ParsePrice(string? text)
    {
        string t = (text ?? "").Trim().Replace(',', '.');
        if(t == "") return null;
        
        return double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value : null;
    }
    
    private void CheckBox_Click(object? sender, RoutedEventArgs e)
    {
        ApplyFilters();
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }
    
    private void Filter_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void ClearFilters_Click(object? sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        MinPriceBox.Text = "";
        MaxPriceBox.Text = "";
        ExpiringCheck.IsChecked = false;
        LowStockCheck.IsChecked = false;
        CategoryFilter.SelectedIndex = 0;
        SupplierFilter.SelectedIndex = 0;
        DescCheck.IsChecked = false;
        SortBox.SelectedIndex = 0;
        ApplyFilters();
    }
    
    private void Stats_Click(object? sender, RoutedEventArgs e)
    {
        var category = CategoryFilter.SelectedItem as Category;
        
        var items = _allProducts.Where(p => category == null || category.Id == 0 || p.CategoryId == category.Id).ToList();
        
        if(items.Count == 0)
        {
            StatsText.Text = "Nav satu statistikai.";
            return;
        }
        
        string categoryName = category?.Name ?? "Visas kategorijas";
        int count = items.Count;
        double average = items.Average(p => p.Price);
        double totalValue = items.Sum(p => p.StockValue);
        
        StatsText.Text = $"{categoryName}: preču skaits {count}, " +
            $"vidējā cena {average:F2} EUR, " + $"noliktavas vērtība {totalValue:F2} EUR";
        
    }

    private async void Add_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var window = new ProductWindow();
            bool? saved = await window.ShowDialog<bool?>(this);

            if (saved == true && window.Result != null)
            {
                ProductRepository.Add(window.Result);
                _allProducts = ProductRepository.GetAll();
                ApplyFilters();
            }
        }
        catch (Exception ex)
        {
            InfoText.Text = "Kļūda: " + ex.Message;
            
        }
    }
    
    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (ProductsGrid.SelectedItem is not Product selected)
            {
                InfoText.Text = "Izvēlieties preci tabulā.";
                return;
            }

            var window = new ProductWindow(selected);
            bool? saved = await window.ShowDialog<bool?>(this);

            if (saved == true && window.Result != null)
            {
                ProductRepository.Update(window.Result);
                _allProducts = ProductRepository.GetAll();
                ApplyFilters();
            }
        }
        catch (Exception ex)
        {
            InfoText.Text = "Kļuda: " + ex.Message;
        }
    }

    private async void Categories_Click(object? sender, RoutedEventArgs e)
    {
        var window = new CategoryWindow();
        await window.ShowDialog(this);

        LoadFilters();
        LoadProducts();
    }
    
    private async void Suppliers_Click(object? sender, RoutedEventArgs e)
    {
        var window = new SupplierWindow();
        await window.ShowDialog(this);
        
        LoadFilters();
        LoadProducts();
    }

    private async Task<bool> ConfirmAsync(string message)
    {
        var window = new ConfirmWindow(message);
        bool? result = await window.ShowDialog<bool?>(this);
        return result == true;
    }
    
    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (ProductsGrid.SelectedItem is not Product selected)
            {
                InfoText.Text = "Izvēlieties preci tabulā.";
                return;
            }

            if (!await ConfirmAsync($"Vai tiešām dzēst preci \"{selected.Name}\"?"))
                return;

            ProductRepository.Delete(selected.Id);
            _allProducts = ProductRepository.GetAll();
            ApplyFilters();
        }
        catch (Exception ex)
        {
            InfoText.Text = "Kļūda: " + ex.Message;
        }
    }

    private async void DeleteZero_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (!await ConfirmAsync("Vai dzēst visas preces ar nulles atlikumu?"))
                return;

            int count = ProductRepository.DeleteOutOfStock();
            _allProducts = ProductRepository.GetAll();
            ApplyFilters();
            InfoText.Text = $"Dzēstas preces: {count}";
        }
        catch (Exception ex)
        {
            InfoText.Text = "Kļūda: " + ex.Message;
        }
    }

    private async void DeleteExpired_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (!await ConfirmAsync("Vai dzēst visas preces ar beigušos derīguma termiņu?"))
                return;

            int count = ProductRepository.DeleteExpired();
            _allProducts = ProductRepository.GetAll();
            ApplyFilters();
            InfoText.Text = $"Dzēstas preces: {count}";
        }
        catch (Exception ex)
        {
            InfoText.Text = "Kļūda: " + ex.Message;
        }
    }

    private void ApplyRole()
    {
        bool canEdit = _user.CanEdit;
        
        AddButton.IsEnabled = canEdit;
        EditButton.IsEnabled = canEdit;
        CategoriesButton.IsEnabled = canEdit;
        SuppliersButton.IsEnabled = canEdit;
        DeleteButton.IsEnabled = canEdit;
        DeleteZeroButton.IsEnabled = canEdit;
        DeleteExpiredButton.IsEnabled = canEdit;
    }

}