using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace To_Do_List_App.Models
{
    public class ToDoModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name= "Task name")]
        public string Title { get; set; }
        [Required]
        [Display(Name="Complete")]
        public bool IsComplete  { get; set; }   
        public DateTime createArt { get; set; }= DateTime.Now;  
    }
}
