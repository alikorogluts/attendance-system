namespace WepApi.Dto.StudentDtos
{
    public class RegisterLessonDto
    {
        public int StudentLessonId { get; set; }
        public string Name { get; set; }
        public int TotalWeeks { get; set; }
        public int CompletedWeeks { get; set; }
        public int MaxAbsence { get; set; }
        public int AbsenceCount { get; set; }
    }

}
