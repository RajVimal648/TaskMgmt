using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagementApp.Models
{
    public class TaskItem
    {
        [Key]
        public int TaskId { get; set; }

        [Required(ErrorMessage = "Task Title is required")]
        [StringLength(200, ErrorMessage = "Task Title cannot exceed 200 characters")]
        [Display(Name = "Task Title")]
        public string TaskTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Task Description is required")]
        [StringLength(1000, ErrorMessage = "Task Description cannot exceed 1000 characters")]
        [Display(Name = "Task Description")]
        public string TaskDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Due Date is required")]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime TaskDueDate { get; set; }

        [Required(ErrorMessage = "Task Status is required")]
        [StringLength(50)]
        [Display(Name = "Task Status")]
        public string TaskStatus { get; set; } = "Pending";

        [StringLength(500)]
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        [Required]
        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Last Updated On")]
        public DateTime LastUpdatedOn { get; set; } = DateTime.Now;

        [Required]
        [StringLength(100)]
        [Display(Name = "Created By Name")]
        public string CreatedByName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Created By User ID")]
        public string CreatedByUserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Updated By Name")]
        public string LastUpdatedByName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Updated By User ID")]
        public string LastUpdatedByUserId { get; set; } = string.Empty;
    }
}
