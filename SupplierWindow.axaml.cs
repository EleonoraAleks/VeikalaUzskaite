using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using VeikalaUzskaite.Data;
using VeikalaUzskaite.Models;

namespace VeikalaUzskaite;

public partial class SupplierWindow : Window
{
    public SupplierWindow()
    {
        InitializeComponent();
        LoadSuppliers();
    }

    private void LoadSuppliers()
    {
        SuppliersGrid.ItemsSource = SupplierRepository.GetAll();
        NameBox.Text = "";
        PhoneBox.Text = "";
        EmailBox.Text = "";
    }

    private void SuppliersGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (SuppliersGrid.SelectedItem is Supplier selected)
        {
            NameBox.Text = selected.Name;
            PhoneBox.Text = selected.Phone;
            EmailBox.Text = selected.Email;
            MessageText.Text = "";
        }
    }
    
    
    private void Add_Click(object? sender, RoutedEventArgs e)
    {
        var supplier = new Supplier
        {
            Name = NameBox.Text?.Trim() ?? "",
            Phone = PhoneBox.Text?.Trim() ?? "",
            Email = EmailBox.Text?.Trim() ?? ""
        };

        string? error = supplier.Validate();
        if (error != null)
        {
            MessageText.Text = error;
            return;
        }

        try
        {
            SupplierRepository.Add(supplier);
            LoadSuppliers();
            MessageText.Text = "";
        }
        catch (Exception ex)
        {
            MessageText.Text = "Kļūda: " + ex.Message;
        }
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (SuppliersGrid.SelectedItem is not Supplier selected)
        {
            MessageText.Text = "Izvēlieties piegādātāju tabulā.";
            return;
        }

        var supplier = new Supplier
        {
            Id = selected.Id,
            Name = NameBox.Text?.Trim() ?? "",
            Phone = PhoneBox.Text?.Trim() ?? "",
            Email = EmailBox.Text?.Trim() ?? ""
        };

        string? error = supplier.Validate();
        if (error != null)
        {
            MessageText.Text = error;
            return;
        }

        try
        {
            SupplierRepository.Update(supplier);
            LoadSuppliers();
            MessageText.Text = "";
        }
        catch (Exception ex)
        {
            MessageText.Text = "Kļūda: " + ex.Message;
        }
    }
    
    private void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if(SuppliersGrid.SelectedItem is not Supplier selected)
        {
            MessageText.Text = "Izvēlieties piegādātāju tabulā.";
            return;
        }
        
        if(SupplierRepository.CountProducts(selected.Id) > 0)
        {
            MessageText.Text = "Piegādātāju nevar dzēst, jo viņam ir preces.";
            return;
        }
        
        try
        {
            SupplierRepository.Delete(selected.Id);
            LoadSuppliers();
            MessageText.Text = "";
        }
        catch (Exception ex)
        {
            MessageText.Text = "Kļūda: " + ex.Message;
        }
    }
    
}