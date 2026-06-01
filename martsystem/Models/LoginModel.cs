using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace martsystem.Models
{
    public class LoginModel
    {
        [Key]
        public int id { get; set; }

        public string name { get; set; }

        public string username { get; set; }

        public string password { get; set; }

        public string role { get; set; }
    }
}