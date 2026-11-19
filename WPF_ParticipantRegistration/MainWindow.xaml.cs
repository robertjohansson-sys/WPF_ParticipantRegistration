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
            // Hämtar text från kontrollerna i XAML
            string name = NameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();

            // Kontrollera att namnet är ifyllt
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Ange ett namn.");
                return;
            }

            // Kontrollera att e-post är ifylld
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Ange en e-postadress.");
                return;
            }

            // Enkel kontroll av e-postadress
            if (!email.Contains("@"))
            {
                MessageBox.Show("E-postadressen måste innehålla @.");
                return;
            }

            // Hämta valt alternativ från ComboBox
            var selectedItem =
                (ComboBoxItem)LevelComboBox.SelectedItem;

            string level = selectedItem.Content.ToString()!;

            // Kontrollera om användaren är medlem
            bool isMember = MemberCheckBox.IsChecked == true;

            // Visa registreringen
            MessageBox.Show(
                $"Namn: {name}\n" +
                $"E-post: {email}\n" +
                $"Nivå: {level}\n" +
                $"Medlem: {isMember}",
                "Registrering lyckades!");
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            // Töm inmatningsfälten
            NameTextBox.Clear();
            EmailTextBox.Clear();

            // Återställ ComboBox till första alternativet
            LevelComboBox.SelectedIndex = 0;

            // Avmarkera CheckBox
            MemberCheckBox.IsChecked = false;

            // Sätt fokus på namnfältet
            NameTextBox.Focus();
        }
    }
}