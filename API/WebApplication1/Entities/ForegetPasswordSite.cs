using System.ComponentModel.DataAnnotations;

namespace WepApi.Entities
{
    public class ForgetPasswordSite
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Url { get; set; }
    }
}
