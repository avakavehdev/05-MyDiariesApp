using MD_WPF.Models;
using MD_WPF.Views;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace MD_WPF
{
    // ✅ Hadaf az sakhtane Repository jologiri az dastresi mostaghim hameye barnamenevis ha be database ast

    public partial class MainWindow : Window
    {
        private List<Diary> allDiaries;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            try
            {
                allDiaries = App.KavehDBContext.Diaries.ToList();
                DiaryDataGrid.ItemsSource = allDiaries;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load diary entries.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnKeepDiary_Click(object sender, RoutedEventArgs e)
        {
            KeepDiary d = new();
            d.ShowDialog();
            LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            EditDiary ed = new((Diary)DiaryDataGrid.SelectedItem);
            ed.ShowDialog();
            LoadData();
        }

        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (allDiaries == null) return;

            string search = SearchBox.Text.ToLower();

            var filteredDiaries = allDiaries
                .Where(d => d.Title.ToLower().Contains(search) || d.Content.ToLower().Contains(search))
                .ToList();

            DiaryDataGrid.ItemsSource = filteredDiaries;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Diary selectedDiaryToDelete = (Diary)DiaryDataGrid.SelectedItem;

            if (selectedDiaryToDelete == null)
            {
                MessageBox.Show("Please select a diary entry to delete.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                App.KavehDBContext.Diaries.Remove(selectedDiaryToDelete);
                App.KavehDBContext.SaveChanges();
                MessageBox.Show("Diary entry deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete the diary entry.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            LoadData();
        }
    }
}