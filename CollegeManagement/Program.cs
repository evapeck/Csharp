using System;
using System.Linq;
using static System.Console;
using CollegeManagementPeck.Data;
using CollegeManagementPeck.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        string connectionString = "Data Source=CollegeDBPeck.db";

        var options = new DbContextOptionsBuilder<CollegeContext>()
            .UseSqlite(connectionString)
            .Options;

        using var context = new CollegeContext(options);

        if (!context.Database.CanConnect())
        {
            WriteLine("Database connection failed!");
            return;
        }

        WriteLine("Database connection successful!");

        int choice = 0;

        while (choice != 9)
        {
            WriteLine("\n===== COLLEGE MANAGEMENT SYSTEM =====");
            WriteLine("1. Display all students");
            WriteLine("2. Search for a student");
            WriteLine("3. Add a student");
            WriteLine("4. Update a student");
            WriteLine("5. Delete a student");
            WriteLine("6. Display all courses");
            WriteLine("7. Display student enrollments");
            WriteLine("8. Display student statistics");
            WriteLine("9. Exit");
            Write("\nEnter your choice: ");

            if (!int.TryParse(ReadLine(), out choice))
            {
                WriteLine("Please enter a valid number.");
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 1:
                        DisplayStudents(context);
                        break;

                    case 2:
                        SearchStudent(context);
                        break;

                    case 3:
                        AddStudent(context);
                        break;

                    case 4:
                        UpdateStudent(context);
                        break;

                    case 5:
                        DeleteStudent(context);
                        break;

                    case 6:
                        DisplayCourses(context);
                        break;

                    case 7:
                        DisplayEnrollments(context);
                        break;

                    case 8:
                        DisplayStatistics(context);
                        break;

                    case 9:
                        WriteLine("Goodbye!");
                        break;

                    default:
                        WriteLine("Please select a number from 1 to 9.");
                        break;
                }
            }
            catch (DbUpdateException)
            {
                WriteLine("A database error occurred. Please check your information and try again.");
            }
            catch (Exception ex)
            {
                WriteLine("An error occurred: " + ex.Message);
            }
        }
    }

    // Display all students
    static void DisplayStudents(CollegeContext context)
    {
        var students = context.Students
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToList();

        WriteLine("\n===== STUDENTS =====");

        if (students.Count == 0)
        {
            WriteLine("No students found.");
            return;
        }

        foreach (var student in students)
        {
            WriteLine($"ID: {student.StudentId}");
            WriteLine($"Name: {student.FirstName} {student.LastName}");
            WriteLine($"Email: {student.Email}");
            WriteLine($"Enrollment Date: {student.EnrollmentDate:d}");
            WriteLine();
        }
    }

    // Search for a student
    static void SearchStudent(CollegeContext context)
    {
        Write("\nEnter student ID: ");

        if (!int.TryParse(ReadLine(), out int studentId))
        {
            WriteLine("Invalid student ID.");
            return;
        }

        var student = context.Students
            .FirstOrDefault(s => s.StudentId == studentId);

        if (student == null)
        {
            WriteLine("Student not found.");
        }
        else
        {
            WriteLine("\nStudent Found:");
            WriteLine($"ID: {student.StudentId}");
            WriteLine($"Name: {student.FirstName} {student.LastName}");
            WriteLine($"Email: {student.Email}");
            WriteLine($"Enrollment Date: {student.EnrollmentDate:d}");
        }
    }

    // Add a student
    static void AddStudent(CollegeContext context)
    {
        Write("\nEnter first name: ");
        string firstName = ReadLine() ?? "";

        Write("Enter last name: ");
        string lastName = ReadLine() ?? "";

        Write("Enter email: ");
        string email = ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName))
        {
            WriteLine("First and last names are required.");
            return;
        }

        var student = new Student
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            EnrollmentDate = DateOnly.FromDateTime(DateTime.Now)
        };

        context.Students.Add(student);
        context.SaveChanges();

        WriteLine("Student added successfully!");
        WriteLine($"New student ID: {student.StudentId}");
    }

    // Update a student
    static void UpdateStudent(CollegeContext context)
    {
        Write("\nEnter the student ID to update: ");

        if (!int.TryParse(ReadLine(), out int studentId))
        {
            WriteLine("Invalid student ID.");
            return;
        }

        var student = context.Students
            .FirstOrDefault(s => s.StudentId == studentId);

        if (student == null)
        {
            WriteLine("Student not found.");
            return;
        }

        WriteLine("Press Enter to keep the current value.");

        Write($"First name ({student.FirstName}): ");
        string firstName = ReadLine() ?? "";

        Write($"Last name ({student.LastName}): ");
        string lastName = ReadLine() ?? "";

        Write($"Email ({student.Email}): ");
        string email = ReadLine() ?? "";

        if (!string.IsNullOrWhiteSpace(firstName))
            student.FirstName = firstName;

        if (!string.IsNullOrWhiteSpace(lastName))
            student.LastName = lastName;

        if (!string.IsNullOrWhiteSpace(email))
            student.Email = email;

        context.SaveChanges();

        WriteLine("Student updated successfully!");
    }

    // Delete a student
    static void DeleteStudent(CollegeContext context)
    {
        Write("\nEnter the student ID to delete: ");

        if (!int.TryParse(ReadLine(), out int studentId))
        {
            WriteLine("Invalid student ID.");
            return;
        }

        var student = context.Students
            .FirstOrDefault(s => s.StudentId == studentId);

        if (student == null)
        {
            WriteLine("Student not found.");
            return;
        }

        bool hasEnrollments = context.Enrollments
            .Any(e => e.StudentId == studentId);

        if (hasEnrollments)
        {
            WriteLine("This student has course enrollments.");
            WriteLine("Delete the enrollments before deleting the student.");
            return;
        }

        Write($"Delete {student.FirstName} {student.LastName}? (Y/N): ");
        string answer = ReadLine() ?? "";

        if (answer.ToUpper() == "Y")
        {
            context.Students.Remove(student);
            context.SaveChanges();

            WriteLine("Student deleted successfully!");
        }
        else
        {
            WriteLine("Deletion cancelled.");
        }
    }

    // Display all courses
    static void DisplayCourses(CollegeContext context)
    {
        var courses = context.Courses
            .OrderBy(c => c.CourseName)
            .ToList();

        WriteLine("\n===== COURSES =====");

        if (courses.Count == 0)
        {
            WriteLine("No courses found.");
            return;
        }

        foreach (var course in courses)
        {
            int enrollmentCount = context.Enrollments
                .Count(e => e.CourseId == course.CourseId);

            WriteLine($"Course ID: {course.CourseId}");
            WriteLine($"Course Name: {course.CourseName}");
            WriteLine($"Credits: {course.Credits}");
            WriteLine($"Students Enrolled: {enrollmentCount}");
            WriteLine();
        }
    }

    // Display student enrollments
    static void DisplayEnrollments(CollegeContext context)
    {
        var enrollments = context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .OrderBy(e => e.Student.LastName)
            .ThenBy(e => e.Student.FirstName)
            .ToList();

        WriteLine("\n===== STUDENT ENROLLMENTS =====");

        if (enrollments.Count == 0)
        {
            WriteLine("No enrollments found.");
            return;
        }

        foreach (var enrollment in enrollments)
        {
            WriteLine($"Student: {enrollment.Student.FirstName} " +
                      $"{enrollment.Student.LastName}");
            WriteLine($"Course: {enrollment.Course.CourseName}");
            WriteLine($"Grade: {enrollment.Grade}");
            WriteLine();
        }
    }

    // Display student statistics
    static void DisplayStatistics(CollegeContext context)
    {
        int totalStudents = context.Students.Count();
        int totalCourses = context.Courses.Count();
        int totalEnrollments = context.Enrollments.Count();

        int studentsEnrolled = context.Enrollments
            .Select(e => e.StudentId)
            .Distinct()
            .Count();

        WriteLine("\n===== COLLEGE STATISTICS =====");
        WriteLine($"Total Students: {totalStudents}");
        WriteLine($"Total Courses: {totalCourses}");
        WriteLine($"Total Enrollments: {totalEnrollments}");
        WriteLine($"Students Enrolled in Courses: {studentsEnrolled}");
    }
}