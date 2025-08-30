using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace StudentCRUDMVC.Models
{
    public class StudentModel
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int Roll_No { get; set; }
        [Required]
        public string Course { get; set; }
        [Required]
        public float Marks { get; set; }

    }
}