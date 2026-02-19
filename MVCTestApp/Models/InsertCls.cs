using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVCTestApp.Models
{
    public class InsertCls
    {
        public int Id { set; get; }
        [Required(ErrorMessage ="Enter the name")]
        public string Name { set; get; }
        [Range(20,50,ErrorMessage ="Enter valid age")]
        public int Age { set; get; }
        [EmailAddress(ErrorMessage ="Enter valid mail id")]
        public string Email { set; get; }
        public string message { set; get; }
    }
}