using System.ComponentModel.DataAnnotations;

namespace Demo1.Models.Dto
{
    public class AccountsDTO
    {
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int balance { get; set; }
        [Required]
        public string branch { get; set; }
    }
}
