using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace shoppingweb.Models
{
    public class UserPhoto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; } = null!;
        [Required]
        public string PhotoPath { get; set; } = null!;
        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
} 