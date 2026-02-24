using System.Data;
using Npgsql;
using Domain.Entities;      
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class EnrollmentService : IEnrollmentService
{
    private const string connectionString = 
        @"Host=localhost;Port=5432;Username=postgres;Database=clients_db;Password=18122006";

    public void EnrollStudent(int studentId, int courseId)
    {
        using var connection = new NpgsqlConnection(connectionString);
        var adapter = new NpgsqlDataAdapter("SELECT * FROM enrollments WHERE 1=0", connection);
        new NpgsqlCommandBuilder(adapter);
        var dataSet = new DataSet();

        adapter.Fill(dataSet, "enrollments");
        var table = dataSet.Tables["enrollments"]!;

        DataRow newRow = table.NewRow();
        newRow["student_id"] = studentId;
        newRow["course_id"] = courseId;
        newRow["enrolled_at"] = DateTime.Now;
        newRow["is_paid"] = false;

        table.Rows.Add(newRow);
        adapter.Update(dataSet, "enrollments");
    }

    public List<Enrollment> GetAllEnrollments()
    {
        var enrollmentList = new List<Enrollment>();
        using var connection = new NpgsqlConnection(connectionString);
        var adapter = new NpgsqlDataAdapter("SELECT * FROM enrollments", connection);
        var dataSet = new DataSet();

        adapter.Fill(dataSet, "enrollments");
        DataTable table = dataSet.Tables["enrollments"]!;

        foreach (DataRow row in table.Rows)
        {
            enrollmentList.Add(new Enrollment
            {
                Id = row.Field<int>("id"),
                StudentId = row.Field<int>("student_id"),
                CourseId = row.Field<int>("course_id"),
                EnrolledAt = row.Field<DateTime>("enrolled_at"),
                IsPaid = row.Field<bool>("is_paid")
            });
        }
        return enrollmentList;
    }

    public void DeleteEnrollment(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        var adapter = new NpgsqlDataAdapter($"SELECT * FROM enrollments WHERE id = {id}", connection);
        new NpgsqlCommandBuilder(adapter);
        var dataSet = new DataSet();

        adapter.Fill(dataSet, "enrollments");
        DataTable table = dataSet.Tables["enrollments"]!;

        if (table.Rows.Count > 0)
        {
            table.Rows[0].Delete();
            adapter.Update(dataSet, "enrollments");
        }
    }
}