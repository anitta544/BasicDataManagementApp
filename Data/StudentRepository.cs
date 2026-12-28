using BasicDataManagementApp.Models;
using Microsoft.Data.SqlClient;

namespace BasicDataManagementApp.Data;

public class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public List<Student> GetAll()
    {
        var students = new List<Student>();

        using var connection = new SqlConnection(_connectionString);
        const string sql = "SELECT Id, Name, Email, Course, EnrollmentDate FROM Students ORDER BY Id DESC";
        using var command = new SqlCommand(sql, connection);

        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            students.Add(new Student
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Email = reader.GetString(2),
                Course = reader.GetString(3),
                EnrollmentDate = reader.GetDateTime(4)
            });
        }

        return students;
    }

    public Student? GetById(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = "SELECT Id, Name, Email, Course, EnrollmentDate FROM Students WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        connection.Open();
        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        return new Student
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Email = reader.GetString(2),
            Course = reader.GetString(3),
            EnrollmentDate = reader.GetDateTime(4)
        };
    }

    public void Add(Student student)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"INSERT INTO Students (Name, Email, Course, EnrollmentDate)
                             VALUES (@Name, @Email, @Course, @EnrollmentDate)";
        using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Name", student.Name);
        command.Parameters.AddWithValue("@Email", student.Email);
        command.Parameters.AddWithValue("@Course", student.Course);
        command.Parameters.AddWithValue("@EnrollmentDate", student.EnrollmentDate.Date);

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Update(Student student)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = @"UPDATE Students
                             SET Name = @Name,
                                 Email = @Email,
                                 Course = @Course,
                                 EnrollmentDate = @EnrollmentDate
                             WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Id", student.Id);
        command.Parameters.AddWithValue("@Name", student.Name);
        command.Parameters.AddWithValue("@Email", student.Email);
        command.Parameters.AddWithValue("@Course", student.Course);
        command.Parameters.AddWithValue("@EnrollmentDate", student.EnrollmentDate.Date);

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        const string sql = "DELETE FROM Students WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        connection.Open();
        command.ExecuteNonQuery();
    }
}
