using Assignment_EFCore01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFCore01.Configurations
{
    public class InstructorCourseConfig : IEntityTypeConfiguration<CourseIns>
    {
        public void Configure(EntityTypeBuilder<CourseIns> builder)
        {
            builder.HasKey(C => new {C.InstructorId , C.CourseId});
        }
    }
}
