using Practicccc.Conn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Practicccc.Pages
{
    public partial class PartnersListPage : Page
    {
        List<Partners> partnersList;

        public PartnersListPage()
        {
            InitializeComponent();
            LoadPartners();
            SetupNavigVoidRole();
        }

        private void SetupNavigVoidRole()
        {
            AddBtn.Visibility = Visibility.Collapsed;
            EditBtn.Visibility = Visibility.Collapsed;
            DeleteBtn.Visibility = Visibility.Collapsed;
            HistoryBtn.Visibility = Visibility.Collapsed;

            if (CurrentUser.User != null && CurrentUser.User.Employee != null)
            {
                int? roleId = CurrentUser.User.Employee.Id_role;

                switch (roleId)
                {
                    case 1: 
                        AddBtn.Visibility = Visibility.Visible;
                        EditBtn.Visibility = Visibility.Visible;
                        DeleteBtn.Visibility = Visibility.Visible;
                        HistoryBtn.Visibility = Visibility.Visible;
                        break;

                    case 2:
                        AddBtn.Visibility = Visibility.Visible;
                        EditBtn.Visibility = Visibility.Visible;
                        DeleteBtn.Visibility = Visibility.Collapsed;
                        HistoryBtn.Visibility = Visibility.Collapsed;
                        break;

                    case 3: 
                        AddBtn.Visibility = Visibility.Collapsed;
                        EditBtn.Visibility = Visibility.Collapsed;
                        DeleteBtn.Visibility = Visibility.Collapsed;
                        HistoryBtn.Visibility = Visibility.Collapsed;
                        break;

                    case 4: 
                        AddBtn.Visibility = Visibility.Collapsed;
                        EditBtn.Visibility = Visibility.Collapsed;
                        DeleteBtn.Visibility = Visibility.Collapsed;
                        HistoryBtn.Visibility = Visibility.Visible;
                        break;

                  
                }
            }
        }

        private void LoadPartners()
        {
            try
            {
                partnersList = Connection.connect.Partners.ToList();
                if (partnersList == null)
                {
                    partnersList = new List<Partners>();
                }

                if (PartnersLW != null)
                {
                    PartnersLW.ItemsSource = partnersList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки партнеров: {ex.Message}");
                partnersList = new List<Partners>();
                if (PartnersLW != null)
                {
                    PartnersLW.ItemsSource = partnersList;
                }
            }
        }

        private void FilterAndSortPartners()
        {
            if (partnersList == null)
            {
                LoadPartners();
                if (partnersList == null) return;
            }

            var filteredList = partnersList.ToList();

            string searchText = SearchBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filteredList = filteredList.Where(p =>
                    (p.NamePartner != null && p.NamePartner.ToLower().Contains(searchText)) ||
                    (p.INN != null && p.INN.Contains(searchText)) ||
                    (p.SurnameDirector != null && p.SurnameDirector.ToLower().Contains(searchText)) ||
                    (p.Phone != null && p.Phone.Contains(searchText))
                ).ToList();
            }

            if (SortCombo.SelectedItem is ComboBoxItem selectedItem)
            {
                switch (selectedItem.Content.ToString())
                {
                    case "По названию (А-Я)":
                        filteredList = filteredList.OrderBy(p => p.NamePartner).ToList();
                        break;
                    case "По названию (Я-А)":
                        filteredList = filteredList.OrderByDescending(p => p.NamePartner).ToList();
                        break;
                    case "По рейтингу (убывание)":
                        filteredList = filteredList.OrderByDescending(p => p.Raiting).ToList();
                        break;
                    case "По рейтингу (возрастание)":
                        filteredList = filteredList.OrderBy(p => p.Raiting).ToList();
                        break;
                    default:
                        filteredList = filteredList.OrderBy(p => p.Id_partner).ToList();
                        break;
                }
            }

            if (PartnersLW != null)
            {
                PartnersLW.ItemsSource = filteredList;
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterAndSortPartners();
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterAndSortPartners();
        }

        private void ClearSearchBtn_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            FilterAndSortPartners();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PartnersAddEditPage(new Partners()));
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PartnersLW != null && PartnersLW.SelectedItem is Partners selPartner)
            {
                NavigationService.Navigate(new PartnersAddEditPage(selPartner));
            }
            else
            {
                MessageBox.Show("Не выбран партнер для редактирования", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PartnersLW != null && PartnersLW.SelectedItem is Partners selPartner)
            {
                if (MessageBox.Show($"Вы действительно хотите удалить партнера \"{selPartner.NamePartner}\"?", "Подтверждение удаления", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        Connection.connect.Partners.Remove(selPartner);
                        Connection.connect.SaveChanges();
                        LoadPartners();
                        FilterAndSortPartners();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении партнера: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите партнера для удаления");
            }
        }

        private void HistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PartnersLW != null && PartnersLW.SelectedItem is Partners selPartner)
            {
                NavigationService.Navigate(new OrderHistoryPage(selPartner));
            }
            else
            {
                MessageBox.Show("Выберите партнера для просмотра истории", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Vihod_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}