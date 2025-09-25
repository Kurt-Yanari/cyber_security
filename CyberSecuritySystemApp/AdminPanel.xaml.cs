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
using System.Windows.Shapes;

namespace CyberSecuritySystemApp
{
    /// <summary>
    /// Логика взаимодействия для AdminPanel.xaml
    /// </summary>
    public partial class AdminPanel : Window
    {
        public AdminPanel(User user)
        {
            InitializeComponent();
            _currentUser = user;  
            LoadAttacks();
        }
        private CyberSecuritySystem1Entities1 _context = new CyberSecuritySystem1Entities1();
        private User _currentUser;
        private void LoadAttacks()
        {
            var attacks = _context.FakeAttacks.Include("System").ToList();
            AttacksDataGrid.ItemsSource = attacks;
        }

        private void DeleteAttackButton_Click(object sender, RoutedEventArgs e)
        {
            if (AttacksDataGrid.SelectedItem is FakeAttack selectedAttack)
            {
                var result = MessageBox.Show($"Удалить атаку ID {selectedAttack.AttackID}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    _context.FakeAttacks.Remove(selectedAttack);
                    _context.SaveChanges();
                    LoadAttacks();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите атаку для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAttacks();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
