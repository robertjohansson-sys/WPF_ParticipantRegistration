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

namespace WPF_ParticipantRegistration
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
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            // Hämtar namnet och tar bort blanksteg i början och slutet
            string name = NameTextBox.Text.Trim();

            // Kontrollerar om namnet är tomt eller bara innehåller blanksteg
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Ange ett namn.");
                return;
            }

            // Hämtar det valda alternativet och omvandlar det till ComboBoxItem
            var selectedItem = (ComboBoxItem)LevelComboBox.SelectedItem;

            // Hämtar texten från det valda alternativet
            string level = selectedItem.Content.ToString()!;

            // Kontrollerar om CheckBox är markerad (true eller false)
            bool isMember = MemberCheckBox.IsChecked == true;

            // Visar den insamlade informationen
            MessageBox.Show($"{name} – {level} – medlem: {isMember}");
        }
    }
}