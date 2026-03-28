using Practicccc.Conn;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Practicccc.Pages
{
    public partial class PartnersAddEditPage : Page
    {
        public Partners partner { get; set; }

        public PartnersAddEditPage(Partners _partner)
        {
            InitializeComponent();
            partner = _partner;
            DataContext = partner;
            LoadTypeCB();
        }

        private void LoadTypeCB()
        {
            TypeCB.ItemsSource = Connection.connect.TypeOfBusiness.ToList();
            TypeCB.DisplayMemberPath = "NameBusiness";
            TypeCB.SelectedValuePath = "Id_type";

            if (partner.Id_type.HasValue)
            {
                TypeCB.SelectedValue = partner.Id_type.Value;
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(partner.NamePartner))
            {
                MessageBox.Show("Заполните наименование партнера");
                return;
            }

            try
            {
                if (TypeCB.SelectedItem != null)
                {
                    partner.Id_type = (int)TypeCB.SelectedValue;
                }

                if (partner.Id_partner == 0)
                {
                    Connection.connect.Partners.Add(partner);
                }

                Connection.connect.SaveChanges();
                MessageBox.Show("Операция прошла успешно");
                NavigationService.Navigate(new PartnersListPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}