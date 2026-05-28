using System;
using System.Collections.ObjectModel;
using System.Windows;
using Store_Management_Project2.Data;
using Store_Management_Project2.Model;

namespace Store_Management_Project2.ViewModel
{
    public class TransactionsViewModel : BaseViewModel
    {
        public ObservableCollection<Transaction> Logs { get; set; }

        public TransactionsViewModel()
        {
            Logs = new ObservableCollection<Transaction>();
            LoadLogs();
        }

        private void LoadLogs()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    var logs = context.Transactions;
                    Logs.Clear();
                    foreach (var log in logs)
                        Logs.Add(log);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transactions: {ex.Message}", "Error");
            }
        }
    }
}