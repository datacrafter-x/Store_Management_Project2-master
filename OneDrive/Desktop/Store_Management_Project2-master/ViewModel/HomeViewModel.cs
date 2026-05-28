using Store_Management_Project2.Data;
using System.Windows;
using System.Linq;

namespace Store_Management_Project2.ViewModel
{
    public class HomeViewModel : BaseViewModel
    {
        private int _totalProducts;
        public int TotalProducts
        {
            get => _totalProducts;
            set { _totalProducts = value; OnPropertyChanged(); }
        }

        private int _lowStockCount;
        public int LowStockCount
        {
            get => _lowStockCount;
            set { _lowStockCount = value; OnPropertyChanged(); }
        }

        private int _totalEmployees;
        public int TotalEmployees
        {
            get => _totalEmployees;
            set { _totalEmployees = value; OnPropertyChanged(); }
        }

        private int _totalTransactions;
        public int TotalTransactions
        {
            get => _totalTransactions;
            set { _totalTransactions = value; OnPropertyChanged(); }
        }

        public HomeViewModel()
        {
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    TotalProducts = context.Products.Count();
                    LowStockCount = 0;
                    foreach (var p in context.Products)
                        if (p.StockQuantity <= p.LowStockThreshold) LowStockCount++;
                    TotalEmployees = context.Employees.Count();
                    TotalTransactions = context.Transactions.Count();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error loading stats: {ex.Message}", "Error");
            }
        }
    }
}