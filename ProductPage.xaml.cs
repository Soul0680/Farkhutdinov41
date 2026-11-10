using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Farkhutdinov41
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public ProductPage(User user)
        {
            InitializeComponent();
            if (user != null)
            {

                FIOTB.Text = user.UserSurname + " " + user.UserName + " " + user.UserPatronymic;
                switch (user.UserRole)
                {
                    case 1:
                        RoleTB.Text = "Клиент"; break;
                    case 2:
                        RoleTB.Text = "Менеджер"; break;
                    case 3:
                        RoleTB.Text = "Администратор"; break;
                }
            }
            else
            {
                FIOTB.Text = "Гость";
                RoleTB.Text = "Гость";
            }

                var currentProduct = Farkhutdinov41Entities.GetContext().Product.ToList();
            ProductListView.ItemsSource = currentProduct;
            DiscountComboBox.SelectedIndex = 0;
            UpdateProducts();
        }
        private void UpdateProducts()
        {
            var allProducts = Farkhutdinov41Entities.GetContext().Product.ToList();
            var currentProduct = allProducts;
            if(TBoxSearch.Text != "")
            {
                currentProduct=currentProduct.Where(p=>p.ProductName.ToLower().Contains(TBoxSearch.Text.ToLower())).ToList();
            }
            if (DiscountComboBox.SelectedIndex==1)
            {
                currentProduct=currentProduct.Where(p=>p.ProductDiscountAmount>=0 && p.ProductDiscountAmount<10).ToList();
            }
            if (DiscountComboBox.SelectedIndex == 2)
            {
                currentProduct = currentProduct.Where(p => p.ProductDiscountAmount >= 10 && p.ProductDiscountAmount < 15).ToList();
            }
            if (DiscountComboBox.SelectedIndex == 3)
            {
                currentProduct = currentProduct.Where(p => p.ProductDiscountAmount >= 15).ToList();
            }
            if (RButtonUp.IsChecked == true)
            {
                currentProduct=currentProduct.OrderBy(p => p.ProductCost).ToList();
            }
            if (RButtonDown.IsChecked == true)
            {
                currentProduct = currentProduct.OrderByDescending(p => p.ProductCost).ToList();
            }
            ProductListView.ItemsSource = currentProduct;
            CountTextBlock.Text="кол-во " + currentProduct.Count.ToString()+" из "+ allProducts.Count.ToString();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddPage());
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void RButtonUp_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProducts();
        }

        private void RButtonDown_Checked(object sender, RoutedEventArgs e)
        {
            UpdateProducts();
        }

        private void DiscountComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }
    }
}
