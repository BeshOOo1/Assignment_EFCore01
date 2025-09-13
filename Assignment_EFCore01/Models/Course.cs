using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFCore01.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Duration { get; set; }
        public string? Description { get; set; }
    }
}
