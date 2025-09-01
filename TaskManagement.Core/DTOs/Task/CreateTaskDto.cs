using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Core.DTOs
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Priority { get; set; } = 2; // Medium
        public DateTime? DueDate { get; set; }
        public int CategoryId { get; set; }
        public int UserId { get; set; }
    }
}
