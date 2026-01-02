using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MvcCrudWithAdo.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Name is required")]
        [Display(Name ="User_Name")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Email is required")]
        [Display(Name ="User_Email")]
        [EmailAddress(ErrorMessage ="Enter Valid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Age is required")]
        [Display(Name ="User_Age")]
        [Range(18,60,ErrorMessage ="Age should between 18 to 60")]
        public int Age { get; set; }
    }
}