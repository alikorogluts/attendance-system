namespace WepApi.Dto.AccountDtos
{
    public class RegisterRequestDto
    {
        [System.ComponentModel.DataAnnotations.RegularExpression(@"^[0-9]{6}$")]
        public required string code { get; set; }
        public string email { get; set; }
        public string fullName { get; set; }
        public string password { get; set; }
    }
}
