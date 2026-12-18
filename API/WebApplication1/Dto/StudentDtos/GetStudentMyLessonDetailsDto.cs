namespace WepApi.Dto.StudentDtos
{
    public class GetStudentMyLessonDetailsDto
    {
        public DateTime sessionDate { get; set; }
        public int lessonPeriod { get; set; }
        public TimeSpan startTime { get; set; }
        public TimeSpan endTime { get; set; }
        public string status { get; set; }
        public string explanation { get; set; }
    }
}
