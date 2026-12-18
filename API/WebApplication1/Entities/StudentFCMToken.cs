namespace WepApi.Entities
{
    public class StudentFCMToken
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Token { get; set; }
        public DateTime CreatedAt { get; set; }
        public Student Student { get; set; }
    }
}
