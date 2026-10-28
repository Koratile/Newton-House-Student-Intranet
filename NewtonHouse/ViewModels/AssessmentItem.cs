#nullable disable
namespace NewtonHouse.ViewModels
{
    public class AssessmentItem
    {
        public int AssessmentID { get; set; }  
        public string AssessmentName { get; set; }
        public string Subject { get; set; }
        public string Type { get; set; }
        public int TotalMarks { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }
}