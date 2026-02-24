using System;
using System.Data;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;
namespace Infrastructure.Services;

public class CourseService : ICourseService
{
     private const string connectionString =
        @"Host=localhost;Port=5432;
    Username=postgres;Database=storee_db;Password=18122006";
    public void AddCourse(Course course)
    {
        using var connection = new NpgsqlConnection(connectionString);
        var adapter = new NpgsqlDataAdapter("SELECT * FROM courses WHERE 1=0", connection);
        new NpgsqlCommandBuilder(adapter);
        var dataSet = new DataSet();

        adapter.Fill(dataSet, "courses");
        DataTable table = dataSet.Tables["courses"]!;

        DataRow newRow = table.NewRow();
        newRow["title"] = course.Title;
        newRow["price"] = course.Price;
        newRow["duration_weeks"] = course.DurationWeeks;

        table.Rows.Add(newRow);
        adapter.Update(dataSet, "courses");
    }

    public void DeleteCourse(int id)
    {
        throw new NotImplementedException();
    }

    public List<Course> GetAllCourses()
    {
        var courseList = new List<Course>();
        using var connection = new NpgsqlConnection(connectionString);
        var adapter = new NpgsqlDataAdapter("SELECT * FROM courses", connection);
        var dataSet = new DataSet();

        adapter.Fill(dataSet, "courses");
        DataTable table = dataSet.Tables["courses"]!;

        foreach (DataRow row in table.Rows)
        {
            courseList.Add(new Course
            {
                Id = row.Field<int>("id"),
                Title = row.Field<string>("title")!,
                Price = row.Field<decimal>("price"),
                DurationWeeks = row.Field<int>("duration_weeks")
            });
        }
        return courseList;
    }

    public Course GetCourseById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        var adapter = new NpgsqlDataAdapter("SELECT * FROM courses WHERE id = @id", connection);
        adapter.SelectCommand.Parameters.AddWithValue("id", id);
        var dataSet = new DataSet();

        adapter.Fill(dataSet, "courses");
        DataTable table = dataSet.Tables["courses"]!;

        if (table.Rows.Count == 0) return null!;

        DataRow row = table.Rows[0];
        return new Course
        {
            Id = row.Field<int>("id"),
            Title = row.Field<string>("title")!,
            Price = row.Field<decimal>("price"),
            DurationWeeks = row.Field<int>("duration_weeks")
        };
    }

    public void UpdateCourse(Course course)
    {
        using var connection = new NpgsqlConnection(connectionString);
        var adapter = new NpgsqlDataAdapter($"SELECT * FROM courses WHERE id = {course.Id}", connection);
        new NpgsqlCommandBuilder(adapter);
        var dataSet = new DataSet();

        adapter.Fill(dataSet, "courses");
        DataTable table = dataSet.Tables["courses"]!;

        if (table.Rows.Count > 0)
        {
            DataRow row = table.Rows[0];
            row["title"] = course.Title;
            row["price"] = course.Price;
            row["duration_weeks"] = course.DurationWeeks;

            adapter.Update(dataSet, "courses");
        }
    }
    public Course GetMostExpensiveCourse()
{
    using var connection = new NpgsqlConnection(connectionString);
    var sql = "SELECT * FROM courses WHERE price = (SELECT MAX(price) FROM courses) LIMIT 1";
    var adapter = new NpgsqlDataAdapter(sql, connection);
    var dataSet = new DataSet();

    adapter.Fill(dataSet, "expensive_course");
    var table = dataSet.Tables["expensive_course"]!;

    if (table.Rows.Count == 0) return null!;

    var row = table.Rows[0];
    return new Course
    {
        Id = row.Field<int>("id"),
        Title = row.Field<string>("title")!,
        Price = row.Field<decimal>("price"),
        DurationWeeks = row.Field<int>("duration_weeks")
    };
}
public decimal GetAveragePriceOfActiveCourses()
{
    using var connection = new NpgsqlConnection(connectionString);
    var sql = @"SELECT AVG(c.price) 
                FROM courses c 
                INNER JOIN enrollments e ON c.id = e.course_id";
    
    var adapter = new NpgsqlDataAdapter(sql, connection);
    var dataSet = new DataSet();
    adapter.Fill(dataSet, "avg_report");

    var row = dataSet.Tables["avg_report"]!.Rows[0];
    return row[0] == DBNull.Value ? 0 : Convert.ToDecimal(row[0]);
}
}
