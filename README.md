# Course Management System

A simple C# Console Application that demonstrates inheritance, method overriding, constructors, properties, and polymorphism by managing lecture and laboratory course information.

## Features

* Create and manage course information
* Use inheritance with `Course`, `Lecture`, and `Lab`
* Reuse base class properties and methods
* Override `GetCourseInfo()` for specialized course details
* Display lecture information including faculty name
* Display lab information including lab code and room
* Demonstrate constructor inheritance using `base()`

## Code Structure

Course
 ├── CourseName
 ├── CourseCode
 ├── Credits
 └── GetCourseInfo()
       │
       ├── Lecture : Course
       │    ├── LectureName
       │    ├── FacultyName
       │    └── GetCourseInfo()
       │
       └── Lab : Course
            ├── LabName
            ├── LabCode
            ├── LabRoom
            └── GetCourseInfo()

CourseManagement
 └── Main()
      ├── Create Lecture
      ├── Create Lab
      └── Display Course Information


## OOP Concepts Used

* Inheritance — `Lecture` and `Lab` inherit from `Course`.
* Encapsulation — Course information is stored using properties.
* Method Overriding — `GetCourseInfo()` is overridden in child classes.
* Polymorphism — Different course types provide their own implementation of `GetCourseInfo()`.
* Constructor Chaining — Child constructors use `base()` to initialize the parent class.

## Output

---C# Class Details---

Course Name: Programming in C#
Course Code: CSC 433
Credits: 3H
Lecture Name: Polymorphism in C#
Faculty Name: Maksud Mubin

---C# Lab Class Details---

Course Name: Programming in C#
Course Code: CSC 434
Credits: 1H
Lab Name: C# Lab
Lab Code: CSC 434
Lab Room: 1002

## Technologies

*C# • .NET Console Application • OOP • Inheritance • Polymorphism • Method Overriding • Constructors • Properties*
