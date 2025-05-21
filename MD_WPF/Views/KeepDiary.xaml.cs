using MD_WPF.Models;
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

namespace MD_WPF.Views
{
    /// <summary>
    /// Interaction logic for KeepDiary.xaml
    /// </summary>
    public partial class KeepDiary : Window
    {
        public KeepDiary()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) || string.IsNullOrWhiteSpace(ContentBox.Text))
            {
                MessageBox.Show("Please fill in both Title and Content before saving.", "Missing Information", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            Diary diary = new()
            {
                DiaryID = Guid.NewGuid(),
                Title = TitleBox.Text,
                Date = DateTime.Now,
                Content = ContentBox.Text,
            };

            try
            {
                App.KavehDBContext.Diaries.Add(diary);
                App.KavehDBContext.SaveChanges();
                MessageBox.Show("Diary entries loaded successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load diary entries.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
