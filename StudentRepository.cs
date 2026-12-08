using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public class StudentRepository
    {
        // CREATE
        public bool Add(Student student)
        {
            using SqlConnection conn =
                DatabaseConnection.GetConnection();

            string query = @"INSERT INTO Students
                (FullName, Course, YearLevel)
                VALUES (@FullName, @Course, @YearLevel)";

            using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@FullName",
                SqlDbType.NVarChar, 100).Value = student.FullName;

            cmd.Parameters.Add("@Course",
                SqlDbType.NVarChar, 20).Value = student.Course;

            cmd.Parameters.Add("@YearLevel",
                SqlDbType.Int).Value = student.YearLevel;

            conn.Open();

            return cmd.ExecuteNonQuery() == 1;
        }

        // READ
        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            using SqlConnection conn =
                DatabaseConnection.GetConnection();

            string query = @"SELECT StudentId, FullName,
                Course, YearLevel FROM Students
                ORDER BY StudentId";

            using SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Course = reader.GetString(2),
                    YearLevel = reader.GetInt32(3)
                });
            }

            return students;
        }

        // UPDATE
        public bool Update(Student student)
        {
            using SqlConnection conn =
                DatabaseConnection.GetConnection();

            string query = @"UPDATE Students
                SET FullName = @FullName,
                    Course = @Course,
                    YearLevel = @YearLevel
                WHERE StudentId = @StudentId";

            using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@FullName",
                SqlDbType.NVarChar, 100).Value = student.FullName;

            cmd.Parameters.Add("@Course",
                SqlDbType.NVarChar, 20).Value = student.Course;

            cmd.Parameters.Add("@YearLevel",
                SqlDbType.Int).Value = student.YearLevel;

            cmd.Parameters.Add("@StudentId",
                SqlDbType.Int).Value = student.StudentId;

            conn.Open();

            return cmd.ExecuteNonQuery() == 1;
        }

        // DELETE
        public bool Delete(int studentId)
        {
            using SqlConnection conn =
                DatabaseConnection.GetConnection();

            string query = @"DELETE FROM Students
                WHERE StudentId = @StudentId";

            using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@StudentId",
                SqlDbType.Int).Value = studentId;

            conn.Open();

            return cmd.ExecuteNonQuery() == 1;
        }
    }
}