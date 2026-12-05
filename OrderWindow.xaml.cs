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
using System.Windows.Shapes;

namespace Farkhutdinov41
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        List<OrderProduct> selectedOrderProducts = new List<OrderProduct>();
        List<Product> selectedProducts = new List<Product>();
        private int? _clientId;
        private Order currentOrder=new Order();
        public OrderWindow(List<OrderProduct> selectedOrderProducts, List<Product> selectedProducts, string FIO, int? clientId)
        {
            InitializeComponent();
            _clientId=clientId;
            var currentPickups = Farkhutdinov41Entities.GetContext().PickupPoint.ToList();
            PickupCB.ItemsSource = currentPickups;

            ClientTB.Text = FIO;
            TBOrderID.Text = selectedOrderProducts.First().OrderID.ToString();
            ShoeListView.ItemsSource = selectedProducts;
            foreach (Product p in selectedProducts)
            {
                p.Count = 1;
                foreach (OrderProduct q in selectedOrderProducts)
                {
                    if (p.ProductArticleNumber == q.ProductArticleNumber)
                        p.Count = q.Count;
                }
            }

            this.selectedOrderProducts = selectedOrderProducts;
            this.selectedProducts = selectedProducts;
            OrderDP.SelectedDate = DateTime.Now;
            SetDeliveryDate();
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal totalSum = 0;
            decimal totalDiscount = 0;
            foreach (var op in selectedOrderProducts)
            {
                var product = selectedProducts.FirstOrDefault(p=>p.ProductArticleNumber==op.ProductArticleNumber);

                if (product != null)
                {
                    decimal price = Convert.ToDecimal(product.ProductCost);
                    decimal discountPercent = Convert.ToDecimal(product.ProductDiscountAmount);
                    decimal finalPrice = price * (100 - discountPercent) / 100;
                    totalSum += finalPrice*op.Count;
                    totalDiscount += (price-finalPrice)*op.Count;
                }
                totalSumTB.Text = $"Итого: {totalSum:0} руб";
                if (totalDiscount > 0)
                {
                    totalDiscountTB.Text = $"Скидка: {totalDiscount:0} руб";
                }
                else
                    totalDiscountTB.Text = "";
            }
        }

        private void SetDeliveryDate()
        {
            int days = 3;
            foreach(var p in selectedProducts)
            {
                if(p.ProductQuantityInStock<=3)
                {
                    days = 6;
                    break;
                }
            }
            DeliveryDP.SelectedDate = DateTime.Now.AddDays(days);
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var allOrders = Farkhutdinov41Entities.GetContext().Order.ToList();
                int maxCode = 0;
                if(allOrders.Count>0)
                {
                    maxCode = allOrders.Max(o => o.OrderCode);
                }
                currentOrder.OrderDate = DateTime.Now;
                currentOrder.OrderDeliveryDate = DeliveryDP.SelectedDate ?? DateTime.Now;
                currentOrder.OrderPickupPoint = (PickupCB.SelectedItem as PickupPoint).PickupPointID;
                currentOrder.OrderStatus = "Новый";
                currentOrder.OrderCode = maxCode + 1;
                currentOrder.ClienID=_clientId;
                Farkhutdinov41Entities.GetContext().Order.Add(currentOrder);
                Farkhutdinov41Entities.GetContext().SaveChanges();
                foreach (var op in selectedOrderProducts)
                {
                    op.OrderID = currentOrder.OrderID;
                    Farkhutdinov41Entities.GetContext().OrderProduct.Add(op);
                }
                Farkhutdinov41Entities.GetContext().SaveChanges();
                MessageBox.Show("Заказ сохранен!");
                this.DialogResult = true;
                this.Close();
            }
            catch(Exception ex)
            { 
                MessageBox.Show("Ошибка при сохранении: " + ex.Message); 
            }
        }

        private void BtnMinus_Click(object sender, RoutedEventArgs e)
        {
            var prod = (sender as Button).DataContext as Product;
            if (prod.Count>1)
            {
                prod.Count--;
                var selectedOP = selectedOrderProducts.FirstOrDefault(p => p.ProductArticleNumber == prod.ProductArticleNumber);
                if (selectedOP != null)
                {
                    selectedOP.Count--;
                }
            }
            else
            {
                selectedOrderProducts.RemoveAll(p=>p.ProductArticleNumber==prod.ProductArticleNumber);
                selectedProducts.Remove(prod);
            }
            SetDeliveryDate();
            UpdateTotals();
            ShoeListView.Items.Refresh();
        }

        private void BtnPlus_Click(object sender, RoutedEventArgs e)
        {
            var prod = (sender as Button).DataContext as Product;
            prod.Count++;
            var selectedOP=selectedOrderProducts.FirstOrDefault(p=>p.ProductArticleNumber == prod.ProductArticleNumber);
            if (selectedOP != null)
            { 
                selectedOP.Count++;
            }
            SetDeliveryDate();
            UpdateTotals();
            ShoeListView.Items.Refresh(); 
        }
    }
}
