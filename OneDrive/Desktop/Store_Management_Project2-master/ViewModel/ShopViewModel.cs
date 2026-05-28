using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using Store_Management_Project2.Data;
using Store_Management_Project2.Model;

namespace Store_Management_Project2.ViewModel
{
    public class ShopViewModel : BaseViewModel
    {
        public ObservableCollection<Product> AvailableProducts { get; set; }
        public ObservableCollection<Product> CartItems { get; set; }

        private decimal _totalPrice;
        public decimal TotalPrice
        {
            get => _totalPrice;
            set { _totalPrice = value; OnPropertyChanged(); }
        }

        public ICommand AddToCartCommand { get; set; }
        public ICommand CheckoutCommand { get; set; }

        public ShopViewModel()
        {
            AvailableProducts = new ObservableCollection<Product>();
            CartItems = new ObservableCollection<Product>();

            LoadAvailableProducts();

            AddToCartCommand = new RelayCommand(ExecuteAddToCart);
            CheckoutCommand = new RelayCommand(ExecuteCheckout, CanExecuteCheckout);
        }

        private void LoadAvailableProducts()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var products = context.Products.ToList();
                    AvailableProducts.Clear();
                    foreach (var prod in products)
                        AvailableProducts.Add(prod);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching products: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteAddToCart(object parameter)
        {
            if (parameter is Product selectedProduct)
            {
                CartItems.Add(selectedProduct);
                TotalPrice = CartItems.Sum(item => item.Price);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private bool CanExecuteCheckout(object parameter) => CartItems != null && CartItems.Count > 0;

        private void ExecuteCheckout(object parameter)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var groupedItems = CartItems.GroupBy(item => item.ProductId);
                    var itemsSummary = new System.Text.StringBuilder();

                    foreach (var group in groupedItems)
                    {
                        int productId = group.Key;
                        int quantityBought = group.Count();
                        var dbProduct = context.Products.FirstOrDefault(p => p.ProductId == productId);
                        if (dbProduct != null)
                        {
                            dbProduct.StockQuantity -= quantityBought;
                            if (dbProduct.StockQuantity < 0) dbProduct.StockQuantity = 0;
                            itemsSummary.Append($"{dbProduct.Name} x{quantityBought}, ");
                        }
                    }

                    context.SaveChanges();
                    LogTransaction($"Sale Completed: {itemsSummary.ToString().TrimEnd(',', ' ')} | Total: {TotalPrice:N2} EGP");
                }

                MessageBox.Show("Checkout successful! Stock quantities updated.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                CartItems.Clear();
                TotalPrice = 0;
                LoadAvailableProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during checkout: {ex.Message}", "Checkout Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            CommandManager.InvalidateRequerySuggested();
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