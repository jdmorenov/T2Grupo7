using System;
using System.Collections.Generic;

namespace T2Grupo7.Models;

public partial class Course
{
    public int Id 
    { get; set; }

    public string Name 
    { get; set; } = null!;

    public int Credit 
    { get; set; }

    public string? Description 
    { get; set; }

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}
