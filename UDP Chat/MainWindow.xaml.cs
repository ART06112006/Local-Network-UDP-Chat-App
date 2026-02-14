using System.Collections.ObjectModel;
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
using UDP_Chat.Models;
using UDP_Chat.Services;

namespace UDP_Chat
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ClientService _clientService = new();
        private readonly ServerService _serverService = new();

        public ObservableCollection<Message> Messages { get; set; } = new();

        private bool _serverStop = false;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private async void SwitchButton_Click(object sender, RoutedEventArgs e)
        {
            if (SwitchButton.Content.ToString() == "ON")
            {
                SwitchButton.Content = "OFF";
                ClearButton.IsEnabled = true;
                SendMessageButton.IsEnabled = true;
                _serverStop = false;

                while (!_serverStop)
                {
                    Messages.Add(await _serverService.RecieveMessageAsync());
                }
            }
            else if (SwitchButton.Content.ToString() == "OFF")
            {
                SwitchButton.Content = "ON";
                ClearButton.IsEnabled = false;
                SendMessageButton.IsEnabled = false;
                _serverStop = true;
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            Messages.Clear();
        }

        private async void SendMessageButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(MessageTextBox.Text))
            {
                await _clientService.SendMessageAsync(MessageTextBox.Text);
            }
        }
    }
}