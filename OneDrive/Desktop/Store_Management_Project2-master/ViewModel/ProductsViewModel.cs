using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using Store_Management_Project2.Data;
using Store_Management_Project2.Model;

namespace Store_Management_Project2.ViewModel
{
    public class ProductsViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        public ObservableCollection<Product> ProductsList { get; set; }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        private Product _newProduct;
        public Product NewProduct
        {
            get => _newProduct;
            set { _newProduct = value; OnPropertyChanged(); }
        }

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();

                if (_selectedProduct != null)
                {
                    NewProduct = new Product
                    {
                        ProductId = _selectedProduct.ProductId,
                        Name = _selectedProduct.Name,
                        SKU = _selectedProduct.SKU,
                        Price = _selectedProduct.Price,
                        StockQuantity = _selectedProduct.StockQuantity,
                        LowStockThreshold = _selectedProduct.LowStockThreshold
                    };
                }
                else
                {
                    NewProduct = new Product();
                }

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand AddProductCommand { get; set; }
        public ICommand EditProductCommand { get; set; }
        public ICommand DeleteProductCommand { get; set; }

        public ProductsViewModel()
        {
            _context = new AppDbContext();
            _context.Database.EnsureCreated();
            _context.Products.Load();
            ProductsList = _context.Products.Local.ToObservableCollection();

            NewProduct = new Product();

            AddProductCommand = new RelayCommand(ExecuteAddProduct, CanExecuteAddProduct);
            EditProductCommand = new RelayCommand(ExecuteEditProduct, CanExecuteSelectionBasedCommand);
            DeleteProductCommand = new RelayCommand(ExecuteDeleteProduct, CanExecuteSelectionBasedCommand);
        }

        private bool CanExecuteAddProduct(object parameter)
        {
            return SelectedProduct == null &&
                   !string.IsNullOrWhiteSpace(NewProduct.Name) &&
                   !string.IsNullOrWhiteSpace(NewProduct.SKU) &&
                   NewProduct.Price > 0;
        }

        private void ExecuteAddProduct(object parameter)
        {
            try
            {
                _context.Products.Add(NewProduct);
                _context.SaveChanges();
                LogTransaction($"Product Added: {NewProduct.Name} (SKU: {NewProduct.SKU}) - Price: {NewProduct.Price:N2} EGP");
                ResetForm();
                MessageBox.Show("Product added to Database successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving to database: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteSelectionBasedCommand(object parameter) => SelectedProduct != null;

        private void ExecuteEditProduct(object parameter)
        {
            try
            {
                var productInDb = _context.Products.Find(SelectedProduct.ProductId);
                if (productInDb != null)
                {
                    productInDb.Name = NewProduct.Name;
                    productInDb.SKU = NewProduct.SKU;
                    productInDb.Price = NewProduct.Price;
                    productInDb.StockQuantity = NewProduct.StockQuantity;
                    productInDb.LowStockThreshold = NewProduct.LowStockThreshold;

                    _context.SaveChanges();
                    LogTransaction($"Product Updated: {productInDb.Name} (SKU: {productInDb.SKU})");
                    MessageBox.Show("Product updated in Database successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating database: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteDeleteProduct(object parameter)
        {
            var result = MessageBox.Show($"Are you sure you want to delete '{SelectedProduct.Name}' from Database?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var productInDb = _context.Products.Find(SelectedProduct.ProductId);
                    if (productInDb != null)
                    {
                        string name = productInDb.Name;
                        _context.Products.Remove(productInDb);
                        _context.SaveChanges();
                        LogTransaction($"Product Deleted: {name}");
                        ResetForm();
                        MessageBox.Show("Product deleted from Database successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting from database: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ResetForm()
        {
            SelectedProduct = null;
            NewProduct = new Product();
        }

        private void LogTransaction(string description)
        {
            try
            {
                using (var ctx = new AppDbContext())
                {
                    ctx.Transactions.Add(new Transaction { Description = description, Timestamp = DateTime.Now });
                    ctx.SaveChanges();
                }
            }
            catch { }
        }
    }
}