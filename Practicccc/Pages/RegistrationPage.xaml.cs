using Practicccc.Conn;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Practicccc.Pages
{
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
            LoadComboxes();
        }

        private void LoadComboxes()
        {
            try
            {
                familyStatusCombo.ItemsSource = Connection.connect.FamilyStatus.ToList();
                healthCombo.ItemsSource = Connection.connect.Health.ToList();
                positionCombo.ItemsSource = Connection.connect.Role.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void registration_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(login.Text) ||
                string.IsNullOrWhiteSpace(password.Password) ||
                string.IsNullOrWhiteSpace(surname.Text) ||
                string.IsNullOrWhiteSpace(name.Text) ||
                birthday.SelectedDate == null ||
                string.IsNullOrWhiteSpace(passportSeries.Text) ||
                string.IsNullOrWhiteSpace(passportNumber.Text) ||
                familyStatusCombo.SelectedItem == null ||
                healthCombo.SelectedItem == null ||
                positionCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка регистрации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Connection.connect.Logins.Count(x => x.Login == login.Text) > 0)
            {
                MessageBox.Show("Такой пользователь уже существует", "Ошибка регистрации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Employee employeeObj = new Employee
                {
                    Surname = surname.Text.Trim(),
                    Name = name.Text.Trim(),
                    Patronumic = string.IsNullOrWhiteSpace(patronymic.Text) ? null : patronymic.Text.Trim(),
                    Birthday = birthday.SelectedDate.Value,
                    PassportNumber = passportNumber.Text.Trim(),
                    PassportSeria = passportSeries.Text.Trim(),
                    Id_family = (int)familyStatusCombo.SelectedValue,
                    Id_health = (int)healthCombo.SelectedValue,
                    Id_role = (int)positionCombo.SelectedValue
                };

                Connection.connect.Employee.Add(employeeObj);
                Connection.connect.SaveChanges();

                Logins loginsObj = new Logins
                {
                    Login = login.Text.Trim(),
                    Password = password.Password.Trim(),
                    Id_user = employeeObj.Id_employee
                };

                Connection.connect.Logins.Add(loginsObj);
                Connection.connect.SaveChanges();

                MessageBox.Show("Успешная регистрация", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new LoginPage());
            }
            catch
            {
                MessageBox.Show("Ошибка при добавлении данных", "Ошибка регистрации", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}