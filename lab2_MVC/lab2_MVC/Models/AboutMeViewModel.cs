namespace lab2_MVC.Models
{
    public class QaItem
    {
        public int Number { get; set; }
        public string Question { get; set; } = "";
        public string Answer { get; set; } = "";
    }

    public class AboutMeViewModel
    {
        public string FullName { get; set; } = "";
        public string StudentNumber { get; set; } = "";
        public string EmailMasked { get; set; } = "";
        public string AboutParagraph { get; set; } = "";
        public string CourseExpectationsParagraph { get; set; } = "";
        public List<QaItem> QaList { get; set; } = new();
    }
}