using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Common;

namespace Terminal
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using TcpClient tcpClient = new TcpClient("127.0.0.1", 5000);
                using NetworkStream stream = tcpClient.GetStream();
                using StreamReader streamReader = new StreamReader(stream);

                string json = streamReader.ReadToEnd();
                var news = JsonSerializer.Deserialize<List<NewItem>>(json);
                dataGrid.ItemsSource = news;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}