using System;
using System.Data;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class StudentService : IStudentService
{
       private const string connectionString =
    @"Host=localhost;Port=5432;
    Username=postgres;Database=storee_db;Password=18122006";
    public void AddStudent(Student student)
    {
        using var connection = new NpgsqlConnection(connectionString);
    var adapter = new NpgsqlDataAdapter("SELECT * FROM students WHERE 1=0", connection);
    var builder = new NpgsqlCommandBuilder(adapter);
    var dataSet = new DataSet();
    
    adapter.Fill(dataSet, "students");
    DataTable table = dataSet.Tables["students"]!;

    DataRow newRow = table.NewRow();
    newRow["full_name"] = student.FullName;
    newRow["email"] = student.Email;
    newRow["birth_date"] = student.BirthDate;

    table.Rows.Add(newRow);
    adapter.Update(dataSet, "students");
    }

    public void DeleteStudent(int id)
    {
       using var connection = new NpgsqlConnection(connectionString);
    var sql = $"SELECT * FROM students WHERE id = {id}";
    var adapter = new NpgsqlDataAdapter(sql, connection);
    var builder = new NpgsqlCommandBuilder(adapter); 
    
    var dataSet = new DataSet();
    adapter.Fill(dataSet, "students");
    DataTable table = dataSet.Tables["students"]!;

    if (table.Rows.Count > 0)
    {
        table.Rows[0].Delete(); 
        adapter.Update(dataSet, "students");
    }
    }

    public List<Student> GetAllStudents()
    {
        var studentList = new List<Student>();
       using var connection = new NpgsqlConnection(connectionString);
         connection.Open();
         var sql = "SELECT * FROM students";
         var adapter = new  NpgsqlDataAdapter(sql, connection);
         var dataSet = new DataSet();
         adapter.Fill(dataSet, "students");
         DataTable studentsTable = dataSet.Tables["students"];
        foreach (DataRow row in studentsTable.Rows)
    {
        studentList.Add(new Student
        {
            Id = row.Field<int>("id"),
            FullName = row.Field<string>("full_name")!,
            Email = row.Field<string>("email")!,
            BirthDate = row.Field<DateTime>("birth_date")
        });
    }
    return studentList;
    }

    public Student GetStudentById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
    var sql = "SELECT * FROM students WHERE id = @id";
    var adapter = new NpgsqlDataAdapter(sql, connection);
    adapter.SelectCommand.Parameters.AddWithValue("id", id);
    
    var dataSet = new DataSet();
    adapter.Fill(dataSet, "students");
    DataTable table = dataSet.Tables["students"]!;

    if (table.Rows.Count == 0) return null!;

    DataRow row = table.Rows[0];
    return new Student
    {
        Id = row.Field<int>("id"),
        FullName = row.Field<string>("full_name")!,
        Email = row.Field<string>("email")!,
        BirthDate = row.Field<DateTime>("birth_date")
    };
    }

    public void UpdateStudent(Student student)
    {
    using var connection = new NpgsqlConnection(connectionString);
    var sql = $"SELECT * FROM students WHERE id = {student.Id}";
    var adapter = new NpgsqlDataAdapter(sql, connection);
    var builder = new NpgsqlCommandBuilder(adapter); 
    var dataSet = new DataSet();
    adapter.Fill(dataSet, "students");
    DataTable table = dataSet.Tables["students"]!;

    if (table.Rows.Count > 0)
    {
        DataRow row = table.Rows[0];
        row["full_name"] = student.FullName;
        row["email"] = student.Email;
        row["birth_date"] = student.BirthDate;

        adapter.Update(dataSet, "students");
    }
    }
    public DataTable GetStudentsCountPerCourse()
{
    using var connection = new NpgsqlConnection(connectionString);
    var sql = @"SELECT c.title, COUNT(e.id) as count
                FROM courses c
                LEFT JOIN enrollments e ON c.id = e.course_id
                GROUP BY c.id, c.title";
    
    var adapter = new NpgsqlDataAdapter(sql, connection);
    var dataSet = new DataSet();
    adapter.Fill(dataSet, "report");

    return dataSet.Tables["report"]!;
}
public List<Student> GetStudentsWithoutCourses()
{
    var studentList = new List<Student>();
    using var connection = new NpgsqlConnection(connectionString);
    var sql = "SELECT * FROM students WHERE id NOT IN (SELECT student_id FROM enrollments)";
    
    var adapter = new NpgsqlDataAdapter(sql, connection);
    var dataSet = new DataSet();
    adapter.Fill(dataSet, "lazy_students");

    foreach (DataRow row in dataSet.Tables["lazy_students"]!.Rows)
    {
        studentList.Add(new Student
        {
            Id = row.Field<int>("id"),
            FullName = row.Field<string>("full_name")!,
            Email = row.Field<string>("email")!,
            BirthDate = row.Field<DateTime>("birth_date")
        });
    }
    return studentList;
}
}
