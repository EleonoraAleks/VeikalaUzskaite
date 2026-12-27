using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using VeikalaUzskaite.Data;
using VeikalaUzskaite.Models;

namespace VeikalaUzskaite;

public partial class CategoryWindow : Window
{
    public CategoryWindow()
    {
        InitializeComponent();
        LoadCategories();
    }

    private void LoadCategories()
    {
        CategoriesGrid.ItemsSource = CategoryRepository.GetAll();
        NameBox.Text = "";
        DescriptionBox.Text = "";
    }

    private void CategoriesGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (CategoriesGrid.SelectedItem is Category selected)
        {
            NameBox.Text = selected.Name;
            DescriptionBox.Text = selected.Description;
            MessageText.Text = "";
        }
    }

    private void Add_Click(object? sender, RoutedEventArgs e)
    {
        var category = new Category
        {
            Name = NameBox.Text?.Trim() ?? "",
            Description = DescriptionBox.Text?.Trim() ?? ""
        };

        string? error = category.Validate();
        if (error != null)
        {
            MessageText.Text = error;
            return;
        }

        try
        {
            CategoryRepository.Add(category);
            LoadCategories();
            MessageText.Text = "";
        }
        catch (Exception ex)
        {
            MessageText.Text = "Kļūda: " + ex.Message;
        }
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (CategoriesGrid.SelectedItem is not Category selected)
        {
            MessageText.Text = "Izvēlieties kategoriju tabulā.";
            return;
        }

        var category = new Category
        {
            Id = selected.Id,
            Name = NameBox.Text?.Trim() ?? "",
            Description = DescriptionBox.Text?.Trim() ?? ""
        };

        string? error = category.Validate();
        if (error != null)
        {
            MessageText.Text = error;
            return;
        }

        try
        {
            CategoryRepository.Update(category);
            LoadCategories();
            MessageText.Text = "";
        }
        catch (Exception ex)
        {
            MessageText.Text = "Kļūda: " + ex.Message;
        }
    }

    private void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (CategoriesGrid.SelectedItem is not Category selected)
        {
            MessageText.Text = "Izvēlieties kategoriju tabulā.";
            return;
        }

        if (CategoryRepository.CountProducts(selected.Id) > 0)
        {
            MessageText.Text = "Kategoriju nevar dzēst, jo tajā ir preces.";
            return;
        }

        try
        {
            CategoryRepository.Delete(selected.Id);
            LoadCategories();
            MessageText.Text = "";
        }
        catch (Exception ex)
        {
            MessageText.Text = "Kļūda: " + ex.Message;
        }
    }
}