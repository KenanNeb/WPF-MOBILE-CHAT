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

using AIMLbot;

namespace WPF_MOBILE_CHAT_WB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public User ReceiverUser { get; set; }
        public User SenderUser { get; set; }
        private List<Grid> _chatGrids;

        // Bot bir dəfə, arxa fonda yüklənir (30 mindən çox cavabı var)
        private readonly Task<Bot> _botTask;

        public MainWindow()
        {
            InitializeComponent();
            _chatGrids = new List<Grid>();
            _botTask = Task.Run(() => LoadBot());
        }

        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }

        private Bot LoadBot()
        {
            // AIMLbot "config" və "aiml" qovluqlarını cari qovluqda axtarır
            Environment.CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;

            var bot = new Bot();
            bot.loadSettings();
            bot.isAcceptingUserInput = false;
            bot.loadAIMLFromFiles();
            bot.isAcceptingUserInput = true;

            SenderUser = new User("Boss", bot);
            return bot;
        }

        /// <summary>Yazılan mətnə botun cavabını qaytarır.</summary>
        public async Task<string> GetBotResponseAsync(string text)
        {
            try
            {
                Bot bot = await _botTask;
                Result result = await Task.Run(() => bot.Chat(new Request(text, SenderUser, bot)));
                return string.IsNullOrWhiteSpace(result.Output) ? "..." : result.Output.Trim();
            }
            catch (Exception ex)
            {
                return "Bot cavab verə bilmədi: " + ex.Message;
            }
        }


        private async void t2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                e.Handled = true;
                await SendMessageAsync();
            }
        }
        private Grid CreateMessagePanel(bool sender)
        {
            var grid = new Grid()
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition()
                    {
                        Width = new GridLength(50),
                    },
                    new ColumnDefinition()
                    {
                        Width = new GridLength(),
                    },
                },
            };

            var stackPanel = new StackPanel();

            var ellipse = new Ellipse()
            {
                StrokeThickness = 1,
                Height = 50,
                Width = 50,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(5),
            };
            stackPanel.Children.Add(ellipse);
            grid.Children.Add(stackPanel);
            Grid.SetColumn(stackPanel, 0);
            var border = new Border()
            {
                BorderThickness = new Thickness(0),
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(10),
                Margin = new Thickness(5),
            };

            border.Background = sender
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#48435C"))
                : Brushes.White;
            var stackPanel2 = new StackPanel() { Orientation = Orientation.Vertical };

            var textBlock = new TextBlock()
            {
                Foreground = sender ? Brushes.White : Brushes.Black,
                MaxWidth = 90,
                
                TextWrapping = TextWrapping.Wrap
            };

            textBlock.Text = "Data";

            stackPanel2.Children.Add(textBlock);

            border.Child = stackPanel2;

            grid.Children.Add(border);

            Grid.SetColumn(border, 1);
            return grid;
        }



        private void RefreshChat()
        {
            ListBoxChat.ItemsSource = null;

            ListBoxChat.ItemsSource = _chatGrids;

            if (_chatGrids.Count > 0)
                ListBoxChat.ScrollIntoView(_chatGrids[_chatGrids.Count - 1]);
        }
        private void LoadMessageData(User user, string message, Grid grid)
        {
            var border = grid.Children[1] as Border;
            border.CornerRadius = new CornerRadius(0,15,15,15);
            var stackPanel = border.Child as StackPanel;
            var textBlock = stackPanel.Children[0] as TextBlock;
            textBlock.Text = message + "\n"+ DateTime.Now.ToShortTimeString().PadLeft(message.Length);
            border.Margin =new Thickness(0,5,50,5);
        }

        private void LoadMessageData2(User user, string message, Grid grid)
        {
            var border = grid.Children[1] as Border;
            border.CornerRadius = new CornerRadius(15, 15, 0, 15);
            var stackPanel = border.Child as StackPanel;
            var textBlock = stackPanel.Children[0] as TextBlock;
            textBlock.Text = message +"\n" + DateTime.Now.ToShortTimeString().PadRight(message.Length);
            border.Margin = new Thickness(135,5,0,5);
        }
        private void ReceiveMessage(string text)
        {
            var newGrid = CreateMessagePanel(false);

            LoadMessageData(SenderUser, text, newGrid);

            _chatGrids.Add(newGrid);

            RefreshChat();
        }

        private void AddMyMessage(string text)
        {
            var newGrid = CreateMessagePanel(true);

            LoadMessageData2(ReceiverUser, text, newGrid);

            _chatGrids.Add(newGrid);

            RefreshChat();
        }

        private async Task SendMessageAsync()
        {
            string text = t2.Text.Trim();
            if (text.Length == 0)
            {
                MessageBox.Show(" You did not write anything, please write text", "False Input", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            t2.Text = string.Empty;
            AddMyMessage(text);

            ReceiveMessage(await GetBotResponseAsync(text));
        }

        private async void SendBtn_Click(object sender, RoutedEventArgs e)
        {
            await SendMessageAsync();
        }

        private void Attach_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            if (dialog.ShowDialog(this) == true)
            {
                // Bot faylı oxumur, ona görə yalnız adı yazışmada görünür
                AddMyMessage("📎 " + System.IO.Path.GetFileName(dialog.FileName));
            }
        }
    }
}
