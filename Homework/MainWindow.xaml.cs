using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Linq;

namespace Homework
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            txtName.Focus();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            
            HideMessage();

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                ShowMessage("Введите имя", true);
                txtName.Focus();
                return;
            }

            
            if (string.IsNullOrWhiteSpace(txtAge.Text))
            {
                ShowMessage("Введите возраст", true);
                txtAge.Focus();
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age))
            {
                ShowMessage("Возраст должен быть числом", true);
                txtAge.Focus();
                return;
            }

            if (age < 1 || age > 120)
            {
                ShowMessage("Введите корректный возраст (1-120)", true);
                txtAge.Focus();
                return;
            }

            
            if (txtPassword.Password.Length < 6)
            {
                ShowMessage("Пароль должен содержать минимум 6 символов", true);
                txtPassword.Focus();
                return;
            }

           
            ShowMessage($"Регистрация успешна!\nИмя: {txtName.Text}\nВозраст: {age}", false);

            
            ClearFields();
        }

        private void AgeValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            
            Regex regex = new Regex(@"^[0-9]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private void ShowMessage(string message, bool isError)
        {
            
            var messageBorder = FindVisualChild<Border>(this, "messageBorder");
            if (messageBorder == null)
            {
                
                var grid = FindVisualChild<Grid>(this);
                if (grid != null && grid.Children.Count > 5)
                {
                    messageBorder = grid.Children[5] as Border;
                    if (messageBorder != null)
                    {
                        
                        messageBorder.Name = "messageBorder";
                    }
                }
            }

            if (messageBorder != null)
            {
                messageBorder.Visibility = Visibility.Visible;
                var textBlock = FindVisualChild<TextBlock>(messageBorder);
                if (textBlock != null)
                {
                    textBlock.Text = message;
                    textBlock.Foreground = isError ? Brushes.Red : Brushes.Green;
                }
            }
            else
            {
                
                MessageBox.Show(message, isError ? "Ошибка" : "Успех",
                    MessageBoxButton.OK,
                    isError ? MessageBoxImage.Error : MessageBoxImage.Information);
            }
        }

        private void HideMessage()
        {
            var messageBorder = FindVisualChild<Border>(this, "messageBorder");
            if (messageBorder != null)
            {
                messageBorder.Visibility = Visibility.Collapsed;
            }
        }

        private void ClearFields()
        {
            txtName.Text = string.Empty;
            txtAge.Text = string.Empty;
            txtPassword.Password = string.Empty;
            txtName.Focus();
        }

        
        private T FindVisualChild<T>(DependencyObject parent, string childName = null) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if (child is T typedChild)
                {
                    if (string.IsNullOrEmpty(childName) ||
                        (child is FrameworkElement element && element.Name == childName))
                    {
                        return typedChild;
                    }
                }

                var result = FindVisualChild<T>(child, childName);
                if (result != null) return result;
            }
            return null;
        }
    }
}