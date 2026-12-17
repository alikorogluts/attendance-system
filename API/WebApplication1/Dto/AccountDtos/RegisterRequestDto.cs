namespace WepApi.Dto.AccountDtos
{
    public class RegisterRequestDto
    {
        [System.ComponentModel.DataAnnotations.RegularExpression(@"^[0-9]{6}$")]
        public required string code { get; set; }
        public string email { get; set; }
        [System.ComponentModel.DataAnnotations.StringLength(100, MinimumLength = 1)]
        public string fullName { get; set; }
        [System.ComponentModel.DataAnnotations.StringLength(256, MinimumLength = 6)]
        public string password { get; set; }
    }
}
