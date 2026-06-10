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

namespace zd3_Giniyatullina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Обновить список
        private void UpdateList()
        {
            lstComputers.Items.Clear();
            foreach (var c in Computer.GetComputers())
                lstComputers.Items.Add(c.GetInfo());
        }

        // Добавить базовый класс
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Computer.AddComputer(txtProc.Text, double.Parse(txtFreq.Text), int.Parse(txtRam.Text),
                           txtManuf.Text, int.Parse(txtPrice.Text));
                UpdateList();
                ClearBase();
            }
            catch { MessageBox.Show("Ошибка при добавлении через параметры!"); }
        }

        // Добавить базовый класс (перегрузка 1)
        private void BtnAddObject_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Computer newComputer = new Computer(txtProc.Text, double.Parse(txtFreq.Text),
                                                    int.Parse(txtRam.Text), txtManuf.Text,
                                                    int.Parse(txtPrice.Text));
                Computer.AddComputer(newComputer);
                UpdateList();
                ClearBase();
                MessageBox.Show("Компьютер добавлен через перегрузку!");
            }
            catch { MessageBox.Show("Ошибка при добавлении!"); }
        }

        // Добавить потомка
        private void BtnAddAdv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var adv = new NewComputer(txtAdvProc.Text, double.Parse(txtAdvFreq.Text),
                           int.Parse(txtAdvRam.Text), txtAdvManuf.Text, int.Parse(txtAdvPrice.Text),
                           double.Parse(txtHDD.Text), txtVideo.Text, chkSSD.IsChecked ?? false);
                Computer.AddComputer(adv);
                UpdateList();
                ClearAdv();
            }
            catch { MessageBox.Show("Ошибка при добавлении потомка!"); }
        }

        // Удалить выбранный
        private void BtnRemoveSel_Click(object sender, RoutedEventArgs e)
        {
            if (lstComputers.SelectedIndex >= 0)
            {
                Computer.RemoveComputer(lstComputers.SelectedIndex);
                UpdateList();
            }
            else
            {
                MessageBox.Show("Выберите элемент для удаления");
            }
        }

        // Удалить по имени (перегрузка 1)
        private void BtnRemoveByName_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Удаление по имени процессора",
                Width = 350,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(10),
                    Children = {
                        new TextBlock { Text = "Введите имя процессора:", Margin = new Thickness(0,0,0,10) },
                        new TextBox { Name = "txtInput", Margin = new Thickness(0,0,0,10) },
                        new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            Children = {
                                new Button { Content = "OK", Width = 60, Margin = new Thickness(0,0,5,0), IsDefault = true },
                                new Button { Content = "Отмена", Width = 60 }
                            }
                        }
                    }
                }
            };

            string result = null;
            var mainStack = (StackPanel)dialog.Content;
            var textBox = (TextBox)mainStack.Children[1];
            var buttonPanel = (StackPanel)mainStack.Children[2];
            var okButton = (Button)buttonPanel.Children[0];
            var cancelButton = (Button)buttonPanel.Children[1];

            okButton.Click += (s, args) => { result = textBox.Text; dialog.Close(); };
            cancelButton.Click += (s, args) => dialog.Close();

            dialog.ShowDialog();

            if (!string.IsNullOrEmpty(result))
            {
                Computer.RemoveComputer(result);
                UpdateList();
                MessageBox.Show($"Удалены компьютеры с процессором {result}");
            }
        }

        // Удалить по производителю (перегрузка 2)
        private void BtnRemoveByManufacturer_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Удаление по производителю",
                Width = 350,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(10),
                    Children = {
                        new TextBlock { Text = "Введите название производителя:", Margin = new Thickness(0,0,0,10) },
                        new TextBox { Name = "txtInput", Margin = new Thickness(0,0,0,10) },
                        new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            Children = {
                                new Button { Content = "OK", Width = 60, Margin = new Thickness(0,0,5,0), IsDefault = true },
                                new Button { Content = "Отмена", Width = 60 }
                            }
                        }
                    }
                }
            };

            string result = null;
            var mainStack = (StackPanel)dialog.Content;
            var textBox = (TextBox)mainStack.Children[1];
            var buttonPanel = (StackPanel)mainStack.Children[2];
            var okButton = (Button)buttonPanel.Children[0];
            var cancelButton = (Button)buttonPanel.Children[1];

            okButton.Click += (s, args) => { result = textBox.Text; dialog.Close(); };
            cancelButton.Click += (s, args) => dialog.Close();

            dialog.ShowDialog();

            if (!string.IsNullOrEmpty(result))
            {
                Computer.RemoveComputerByManufacturer(result);
                UpdateList();
                MessageBox.Show($"Удалены все компьютеры производителя {result}");
            }
        }

        // Сортировка через LINQ
        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            Computer.SortByQuality();
            UpdateList();
        }

        // Фильтрация через LINQ
        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            var filtered = Computer.FilterByRam(1024);
            lstComputers.Items.Clear();
            foreach (var c in filtered)
                lstComputers.Items.Add(c.GetInfo());
            if (filtered.Count == 0) MessageBox.Show("Нет компьютеров с RAM > 1024 Мб");
        }

        // Показать все
        private void BtnAll_Click(object sender, RoutedEventArgs e)
        {
            UpdateList();
        }

        private void ClearBase()
        {
            txtProc.Clear(); txtFreq.Clear(); txtRam.Clear();
            txtManuf.Clear(); txtPrice.Clear();
        }

        private void ClearAdv()
        {
            txtAdvProc.Clear(); txtAdvFreq.Clear(); txtAdvRam.Clear();
            txtAdvManuf.Clear(); txtAdvPrice.Clear(); txtHDD.Clear();
            txtVideo.Clear(); chkSSD.IsChecked = false;
        }
    }
}
