using System;
using System.ComponentModel.DataAnnotations;

namespace WinApp.DTO
{
    public enum Gender
    {
        Unknown,
        Male,
        Female
    }

    public class Person
    {
        public int  Id { get; set; }
        [Key]
        public string RegNo { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; } = DateTime.Now.AddYears(-18); 
        public Gender StudentGender { get; set; } = Gender.Unknown;

        
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MobilePhone { get; set; } = string.Empty;
        public string HomePhone { get; set; } = string.Empty;

        
        public string ParentName { get; set; } = string.Empty;
        public string NIC { get; set; } = string.Empty;
        public string ParentContact { get; set; } = string.Empty;
    }
}