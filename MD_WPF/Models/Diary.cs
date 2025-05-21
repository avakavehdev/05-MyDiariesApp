namespace MD_WPF.Models
{
    public class Diary
    {
        public Guid DiaryID { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Content { get; set; }
    }
}
