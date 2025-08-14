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

namespace SquirrelTest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 從 Application.Resources 讀取版本號和名稱
            var appVersion = Application.Current.Resources["ApplicationVersion"]?.ToString();
            var appTitle = Application.Current.Resources["ApplicationTitle"]?.ToString();

            // 設定到 Label
            version.Content = $"版本: {appVersion}";
            name.Content = $"名稱: {appTitle}";
        }
    }
}
