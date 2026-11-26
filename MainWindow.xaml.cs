using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string currentCalculation = "";
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            currentCalculation += ((Button)sender).Content.ToString();
            TextBox1.Text = currentCalculation;
        }

        private void TextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Enter)
            {
                CalculateResult();
            }
        }
        private void ButtonEqual_Click(object sender, RoutedEventArgs e)
        {
            CalculateResult(); 
        }

        private void ButtonClear_Click(object sender, RoutedEventArgs e)
        {
            currentCalculation = "";
            TextBox1.Text = "";
        }

        private void CalculateResult()
        {
            try
            {
                var result = new DataTable().Compute(currentCalculation, null);
                TextBox1.Text = result.ToString();
                currentCalculation = result?.ToString() ?? "";
            }
            catch
            {
                TextBlock1.Text = "Invalid equation";
            }
        }

        private void ButtonEnter_KeyDown(object sender, KeyEventArgs e)
        {

        }
    }
}