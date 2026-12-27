using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using VeikalaUzskaite.Data;
using VeikalaUzskaite.Models;

namespace VeikalaUzskaite;

public partial class ProductWindow : Window
{
    private readonly int _id;
    
    public Product? Result { get; private set; }

    public ProductWindow() : this(null)
    {
        
    }
    public ProductWindow(Product? product)
    {
        InitializeComponent();

        var categories = CategoryRepository.GetAll();
        var suppliers = SupplierRepository.GetAll();
        CategoryBox.ItemsSource =  categories;
        SupplierBox.ItemsSource =  suppliers;

        if (product == null)
        {
            Title = "Jauna prece";
            MinQuantityBox.Text = "0";
            DiscountBox.Text = "0";
            return;
        }

        Title = "Preces labošana";
        _id = product.Id;
        NameBox.Text = product.Name;
        CategoryBox.SelectedItem = categories.FirstOrDefault(c => c.Id == product.CategoryId);
        SupplierBox.SelectedItem =  suppliers.FirstOrDefault(s => s.Id == product.SupplierId);
        PurchasePriceBox.Text = product.PurchasePrice.ToString("F2", CultureInfo.InvariantCulture);
        PriceBox.Text = product.Price.ToString("F2", CultureInfo.InvariantCulture);
        QuantityBox.Text = product.Quantity.ToString();
        MinQuantityBox.Text = product.MinQuantity.ToString();
        DiscountBox.Text = product.Discount.ToString();
        ExpiryBox.Text = product.ExpiryDate?.ToString("dd.MM.yyyy") ?? "";
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (!TryDouble(PurchasePriceBox.Text, out double purchasePrice))
        {
            ShowError("Iepirkuma cenai jābūt skaitlim.");
            return;
        }

        if (!TryDouble(PriceBox.Text, out double price))
        {
            ShowError("Pārdošanas cenai jābūt skaitlim.");
        }

        if (!int.TryParse((QuantityBox.Text ?? "").Trim(), out int quantity))
        {
            ShowError("Daudzumam jābūt veselam skaitlim.");
        }
        
        if (!int.TryParse((MinQuantityBox.Text ?? "").Trim(), out int minQuantity))
        {
            ShowError("Minimālajam atlikumam jābūt veselam skaitlim.");
        }
        
        if (!int.TryParse((DiscountBox.Text ?? "").Trim(), out int discount))
        {
            ShowError("Atlaidei jābūt veselam skaitlim.");
        }

        DateTime? expiry = null;
        string dateText = (ExpiryBox.Text ?? "").Trim();
        if (dateText != "")
        {
            DateTime parsed;
            
            if (!DateTime.TryParseExact(dateText, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out parsed))
            {
                ShowError("Datumam jābūt formātā dd.MM.gggg.");
                return;
            }
            expiry = parsed;
        }
        
        var category = CategoryBox.SelectedItem as Category;
        var supplier = SupplierBox.SelectedItem as Supplier;

        var product = new Product
        {
            Id = _id,
            Name = (NameBox.Text ?? "").Trim(),
            CategoryId = category?.Id ?? 0,
            SupplierId = supplier?.Id ?? 0,
            PurchasePrice = purchasePrice,
            Price = price,
            Quantity = quantity,
            MinQuantity = minQuantity,
            Discount = discount,
            ExpiryDate = expiry,
        };
        
        string? error = product.Validate();
        if (error != null)
        {
            ShowError(error);
            return;
        }
        
        Result = product;
        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
    }

    private static bool TryDouble(string? text, out double value)
    {
        return double.TryParse((text ?? "").Trim().Replace(',', '.'), 
            NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}