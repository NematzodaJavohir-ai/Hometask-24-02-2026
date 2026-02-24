using System.Data;
using Infrastructure.Services;

var studentService = new StudentService();
var courseService = new CourseService();
var enrollmentService = new EnrollmentService();
//task-1
var topCourse = courseService.GetMostExpensiveCourse();
if (topCourse != null)
{
    Console.WriteLine($"{topCourse.Id} | {topCourse.Title} | {topCourse.Price} | {topCourse.DurationWeeks}");
}
//task--2
var countsTable = studentService.GetStudentsCountPerCourse();
foreach (DataRow row in countsTable.Rows)
{
    Console.WriteLine($"{row["title"]} | {row["count"]}");
}
//task-3
decimal avg = courseService.GetAveragePriceOfActiveCourses();
Console.WriteLine($"Average: {avg}");
//task-4
var lazyStudents = studentService.GetStudentsWithoutCourses();
foreach (var s in lazyStudents)
{
    Console.WriteLine($"{s.Id} | {s.FullName} | {s.Email} | {s.BirthDate:yyyy-MM-dd}");
}
