using System.ComponentModel.DataAnnotations;

namespace WepApi.Dto.AccountDtos;

public sealed class ResetPasswordRequestDto
{
    [Required, StringLength(254)]
    public required string email { get; init; }
    [Required, RegularExpression(@"^[0-9]{6}$")]
    public required string code { get; init; }
    [Required, StringLength(128, MinimumLength = 10)]
    public required string newPassword { get; init; }
}
