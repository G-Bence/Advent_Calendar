using System;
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

namespace Advent_Calendar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random rand = new Random();
        private int dayCounter = 1;
        private List<string> presents = new List<string>()
        {
       "egy csoki 🍫", "egy forró tea ☕", "egy mosoly 😊", "egy hópihe ❄️",
       "egy ölelés 🤗", "egy karácsonyi zene 🎶", "egy meleg pulcsi 🧶",
       "egy gyertyafény 🕯️", "egy finom süti 🍪", "egy séta a hóban 🚶‍♀️",
       "egy csillagfény ✨", "egy bögre forralt bor 🍷", "egy boldog emlék 💭",
       "egy karácsonyi mese 📖", "egy szaloncukor 🍬", "egy kis pihenés 😌",
       "egy új remény 💫", "egy meglepetés 🎁", "egy baráti üzenet 💌",
       "egy tábla csoki 🍫", "egy nevetés 😂", "egy dal 🎵", "egy ölelés 💖",
       "egy karácsonyi csoda 🌟"
        };
        public MainWindow()
        {
            InitializeComponent();
            createCalendar();
        }

        private void createCalendar()
        {
            int rows = 6;
            int cols = 4;
            int index = 0;
            string[] emojis = new string[]
            {"🎄", "🎁", "🎅", "🤶", "🧑‍🎄", "⛄", "❄️", "🔔", "🕯️", "🌟", "🧦", "🍪", "🥛", "🍫", "🍬", "🍭", "🍰", "🦌", "🎶", "📯", "🌲", "🛷", "🎀", "🧸" };

            for (int i = 0; i < rows; i++)
            {
                MainGrid.RowDefinitions.Add(new RowDefinition());
            }
            for (int i = 0; i < cols; i++)
            {
                MainGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            List<int> days = Enumerable.Range(1, 24).OrderBy(m => rand.Next()).ToList();


            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Button btn = new Button();
                    btn.Content = $"{emojis[index]} {days[index]}";
                    btn.FontSize = 18;
                    btn.Margin = new Thickness(5);
                    btn.Background = Brushes.LightYellow;
                    btn.Foreground = Brushes.DeepSkyBlue;
                    btn.Click += Button_Click;

                    Grid.SetRow(btn, i);
                    Grid.SetColumn(btn, j);
                    MainGrid.Children.Add(btn);
                    index++;
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            Button button = sender as Button;
            string BContent = button.Content.ToString();
            string[] parts = BContent.Split(' ');
            int day = int.Parse(parts[1]);

            int currentDay = DateTime.Now.Day;

            if (day != dayCounter)
            {
                if (day < dayCounter)
                {
                    MessageBox.Show("This present has already been opened!", "Already Opened!", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                else
                {
                    MessageBox.Show($"Only the day {dayCounter} present can be opened!", "Hey!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            if (day > currentDay)
            {
                MessageBox.Show("You can't open this present yet!", "Too Early!", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            if (dayCounter == 24)
            {
                MessageBox.Show("All presents have been opened!", "Done!", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            else
            {
                MessageBox.Show($"Today is day {dayCounter}", "Advent Present", MessageBoxButton.OK, MessageBoxImage.Information);
                TB_Display.Text = $"Today's gift is: {presents[day - 1]}";
            }

            button.Background = Brushes.BurlyWood;
            dayCounter++;
        }
    }
}