using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Index(nameof(Username), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        public int Id { get; set; }
        //20 characters maximum, unique
        [Column(TypeName = "varchar(20)")]
        public required string Username { get; set; }
        //30 characters maximum, unique, valid email format
        [Column(TypeName = "varchar(30)")]
        [EmailAddress]
        public required string Email { get; set; }
        public required string Password { get; set; }
        //50 characters maximum
        [MaxLength(50)]
        public string? LastName { get; set; }
        //50 characters maximum
        [MaxLength(50)]
        public string? FirstName { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        //15 characters maximum, valid phone number format
        [Column(TypeName = "varchar(15)")]
        [Phone]
        public string? ContactNumber { get; set; }
    }
}
