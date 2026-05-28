using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using Store_Management_Project2.Data;
using Store_Management_Project2.Model;

namespace Store_Management_Project2.ViewModel
{
    public class EmployeesViewModel : BaseViewModel
    {
        private readonly AppDbContext _context;

        public ObservableCollection<Employee> EmployeesList { get; set; }

        private Employee _newEmployee;
        public Employee NewEmployee
        {
            get => _newEmployee;
            set { _newEmployee = value; OnPropertyChanged(); }
        }

        private Employee _selectedEmployee;
        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged();

                if (_selectedEmployee != null)
                {
                    NewEmployee = new Employee
                    {
                        EmployeeId = _selectedEmployee.EmployeeId,
                        Name = _selectedEmployee.Name,
                        Position = _selectedEmployee.Position,
                        Phone = _selectedEmployee.Phone,
                        Email = _selectedEmployee.Email,
                        Salary = _selectedEmployee.Salary
                    };
                }
                else
                {
                    NewEmployee = new Employee();
                }

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand AddEmployeeCommand { get; set; }
        public ICommand EditEmployeeCommand { get; set; }
        public ICommand DeleteEmployeeCommand { get; set; }

        public EmployeesViewModel()
        {
            _context = new AppDbContext();
            _context.Database.EnsureCreated();
            _context.Employees.Load();
            EmployeesList = _context.Employees.Local.ToObservableCollection();

            NewEmployee = new Employee();

            AddEmployeeCommand = new RelayCommand(ExecuteAdd, CanExecuteAdd);
            EditEmployeeCommand = new RelayCommand(ExecuteEdit, CanExecuteSelected);
            DeleteEmployeeCommand = new RelayCommand(ExecuteDelete, CanExecuteSelected);
        }

        private bool CanExecuteAdd(object p)
        {
            return SelectedEmployee == null &&
                   !string.IsNullOrWhiteSpace(NewEmployee?.Name) &&
                   !string.IsNullOrWhiteSpace(NewEmployee?.Position);
        }

        private void ExecuteAdd(object p)
        {
            try
            {
                _context.Employees.Add(NewEmployee);
                _context.SaveChanges();
                LogTransaction($"Employee Added: {NewEmployee.Name} - {NewEmployee.Position}");
                ResetForm();
                MessageBox.Show("Employee added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanExecuteSelected(object p) => SelectedEmployee != null;

        private void ExecuteEdit(object p)
        {
            try
            {
                var emp = _context.Employees.Find(SelectedEmployee.EmployeeId);
                if (emp != null)
                {
                    emp.Name = NewEmployee.Name;
                    emp.Position = NewEmployee.Position;
                    emp.Phone = NewEmployee.Phone;
                    emp.Email = NewEmployee.Email;
                    emp.Salary = NewEmployee.Salary;
                    _context.SaveChanges();
                    LogTransaction($"Employee Updated: {emp.Name}");
                    MessageBox.Show("Employee updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteDelete(object p)
        {
            var result = MessageBox.Show($"Delete '{SelectedEmployee.Name}'?",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var emp = _context.Employees.Find(SelectedEmployee.EmployeeId);
                    if (emp != null)
                    {
                        _context.Employees.Remove(emp);
                        _context.SaveChanges();
                        LogTransaction($"Employee Deleted: {emp.Name}");
                        ResetForm();
                        MessageBox.Show("Employee deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ResetForm()
        {
            SelectedEmployee = null;
            NewEmployee = new Employee();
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