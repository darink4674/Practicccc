using Practicccc.Conn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Practicccc.Pages
{
    public partial class OrderHistoryPage : Page
    {
        public Partners partner { get; set; }
        public List<RequestDetails> orderList { get; set; }

        public OrderHistoryPage(Partners _partner)
        {
            InitializeComponent();
            partner = _partner;
            orderList = new List<RequestDetails>();
            DataContext = this;
            LoadOrderHistory();
        }

        private void LoadOrderHistory()
        {
            orderList = Connection.connect.RequestDetails
                .Where(x => x.Request.Id_partner == partner.Id_partner).ToList();

            OrdersListView.ItemsSource = orderList;
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}