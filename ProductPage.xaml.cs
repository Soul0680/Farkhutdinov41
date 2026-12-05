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
        public List<OrderProduct> selectedOrderProducts=new List<OrderProduct>();   
        public List<Product> selectedProducts = new List<Product>();
        private int? UserId = null;
        public ProductPage(User user)
        {
            InitializeComponent();
            if (user != null)
            {
                FIOTB.Text = user.UserSurname + " " + user.UserName + " " + user.UserPatronymic;
                UserId=user.UserID;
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

        private void ProductListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if(ProductListView.SelectedIndex>=0)
            {
                var prod = ProductListView.SelectedItem as Product;
                selectedProducts.Add(prod);
                int maxId = 0;
                var allOrders = Farkhutdinov41Entities.GetContext().Order.ToList();
                if (allOrders.Count > 0)
                {
                    maxId = allOrders.Max(o => o.OrderID);
                }
                int newOrderID = maxId + 1;
                var newOrderProd = new OrderProduct();
                newOrderProd.OrderID = newOrderID;
                newOrderProd.ProductArticleNumber = prod.ProductArticleNumber;
                newOrderProd.Count = 1;
                var selOp=selectedOrderProducts.Where(p=>p.ProductArticleNumber==prod.ProductArticleNumber).ToList();
                if (selOp.Count() == 0)
                {
                    selectedOrderProducts.Add(newOrderProd);
                }
                else
                {
                    foreach (OrderProduct p in selectedOrderProducts)
                    {
                        if(p.ProductArticleNumber==prod.ProductArticleNumber)
                            p.Count++;
                    }
                }
                OrderBtn.Visibility = Visibility.Visible;
                ProductListView.SelectedIndex = -1;
            }
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)
        {
            selectedProducts=selectedProducts.Distinct().ToList();
            string clientFIO = FIOTB.Text;
            OrderWindow orderWindow = new OrderWindow(selectedOrderProducts, selectedProducts, clientFIO,UserId);
            if(orderWindow.ShowDialog()==true)
            {
                selectedProducts.Clear();
                selectedOrderProducts.Clear();
                OrderBtn.Visibility = Visibility.Collapsed;
            }
        }
    }
}
