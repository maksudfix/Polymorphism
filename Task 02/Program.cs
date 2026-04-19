using System;
class Course
{
    public string CourseName { get; set; }
    public string CourseCode { get; set; }
    public int Credits { get; set; }
    public Course(string courseName, string courseCode, int credits)
    {
        CourseName = courseName;
        CourseCode = courseCode;
        Credits = credits;
    }
    public virtual void GetCourseInfo()
    {
        Console.WriteLine($"Course Name: {CourseName}");
        Console.WriteLine($"Course Code: {CourseCode}");
        Console.WriteLine($"Credits: {Credits}H");
    }
}
class Lecture:Course
{
    public string LectureName { get; set; }
    public string FacultyName { get; set; }
    public Lecture(string coursename, string coursecode, int credits, string lecturename, string facultyname):base(coursename, coursecode, credits)
    {
        LectureName = lecturename;
        FacultyName = facultyname;
    }
    public override void GetCourseInfo()
    {
        base.GetCourseInfo();
        Console.WriteLine($"Lecture Name:{LectureName}");
        Console.WriteLine($"Faculty Name:{FacultyName} ");
    }
}
class Lab : Course
{
    public string LabName { get; set; }
    public string Labcode { get; set; }
    public int LabRoom { get; set; }
    public Lab(string coursename, string coursecode, int credits,string labname, string labcode, int labroom):base(coursename, coursecode, credits)
    {
        LabName = labname;
        Labcode = labcode;
        LabRoom = labroom;
    }
    public override void GetCourseInfo()
    {
        base.GetCourseInfo();
        Console.WriteLine($"Lab Name: {LabName}");
        Console.WriteLine($"Lab Code: {Labcode}");
        Console.WriteLine($"Lab Room: {LabRoom}");
    }
}
class CourseManagement
{
    static void Main()
    {
        Lecture lecture = new Lecture("Programming in C#","CSC 433",3, "Polymorphism in C#", "Maksud Mubin");
        Lab lab = new Lab("Programming in C#", "CSC 434", 1, "C# Lab", "CSC 434", 1002);
        Console.WriteLine("---C# Class Details---\n");
        lecture.GetCourseInfo();
        Console.WriteLine("---C# Lab Class Details---\n");
        lab.GetCourseInfo();
    }
}

