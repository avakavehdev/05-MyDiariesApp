using MD_WPF.Models;
using System.Windows;

namespace MD_WPF.Views
{
    /// <summary>
    /// Interaction logic for EditDiary.xaml
    /// </summary>
    public partial class EditDiary : Window
    {
        public Diary SelectedDiary { get; set; }
        public EditDiary(Diary selectedDiary)
        {
            InitializeComponent();
            SelectedDiary = selectedDiary; // soal ?
            LoadData();
        }

        public void LoadData()
        {
            TitleBox.Text = SelectedDiary.Title;
            ContentBox.Text = SelectedDiary.Content;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) || string.IsNullOrWhiteSpace(ContentBox.Text))
            {
                MessageBox.Show("Please fill in both Title and Content before saving.", "Missing Information", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedDiary.Title = TitleBox.Text;
            SelectedDiary.Content = ContentBox.Text;

            try
            {
                App.KavehDBContext.SaveChanges();
                MessageBox.Show("Diary entries has been successfully edited.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to edit diary entries.\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
