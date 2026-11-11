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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        int failCount = 0;
        public AuthPage()
        {
            InitializeComponent();
        }

        private void GuestLoginBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new ProductPage(null));
            ((MainWindow)Application.Current.MainWindow).BtnBack.Visibility = Visibility.Visible;
        }

        
        private async void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = loginTB.Text;
            string password = passTB.Text;
            if (login == "" || password == "")
            {
                MessageBox.Show("Есть пустые поля");
                return;
            }
            User user = Farkhutdinov41Entities.GetContext().User.ToList().Find(p => p.UserLogin == login && p.UserPassword == password);
            bool isCaptchaOk = true;
            if (CaptchaPanel.Visibility == Visibility.Visible)
            {
                string correctCaptcha = captchaOneWord.Text + captchaTwoWord.Text + captchaThreeWord.Text + captchaFourWord.Text;

                if (CaptchaInput.Text.ToUpper() != correctCaptcha.ToUpper())
                {
                    isCaptchaOk = false;
                }
            }
            if (user != null && isCaptchaOk == true)
            {
                Manager.MainFrame.Navigate(new ProductPage(user));
                ((MainWindow)Application.Current.MainWindow).BtnBack.Visibility = Visibility.Visible;
                loginTB.Text = "";
                passTB.Text = "";
                CaptchaInput.Text = ""; 
            }
            else
            {
                MessageBox.Show("Введены неверные данные или капча");
                loginTB.Text = "";
                passTB.Text = "";
                CaptchaInput.Text = "";
                failCount++;
                if (failCount == 1)
                { 
                    CaptchaPanel.Visibility = Visibility.Visible;
                    CaptchaInput.Visibility = Visibility.Visible;
                    GenerateCaptcha();
                }
                else
                {
                    LoginBtn.IsEnabled = false;
                    await Task.Delay(10000);
                    LoginBtn.IsEnabled = true;
                    GenerateCaptcha();
                }
            }
        }
        private void GenerateCaptcha()
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random rnd = new Random();
            captchaOneWord.Text = chars[rnd.Next(chars.Length)].ToString();
            captchaTwoWord.Text = chars[rnd.Next(chars.Length)].ToString();
            captchaThreeWord.Text = chars[rnd.Next(chars.Length)].ToString();
            captchaFourWord.Text = chars[rnd.Next(chars.Length)].ToString();
            CaptchaInput.Text = "";
        }
    }
}
