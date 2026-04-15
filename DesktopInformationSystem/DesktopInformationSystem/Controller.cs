using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DesktopInformationSystem
{

public class PersonController
{
    string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EducationDB;Integrated Security=True";

        // Add record
        public void Add(Person p)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string q1 = "INSERT INTO persons(name, phone, email, role) OUTPUT INSERTED.ID VALUES(@n,@p,@e,@r)";
                SqlCommand c1 = new SqlCommand(q1, conn);

                c1.Parameters.AddWithValue("@n", p.Name);
                c1.Parameters.AddWithValue("@p", p.Phone);
                c1.Parameters.AddWithValue("@e", p.Email);
                c1.Parameters.AddWithValue("@r", p.Role);

                int id = (int)c1.ExecuteScalar();

                if (p is Teacher t)
                {
                    SqlCommand c = new SqlCommand("INSERT INTO teachers VALUES(@id,@sal,@s1,@s2)", conn);
                    c.Parameters.AddWithValue("@id", id);
                    c.Parameters.AddWithValue("@sal", t.Salary);
                    c.Parameters.AddWithValue("@s1", t.Subject1);
                    c.Parameters.AddWithValue("@s2", t.Subject2);
                    c.ExecuteNonQuery();
                }
                else if (p is Admin a)
                {
                    SqlCommand c = new SqlCommand("INSERT INTO admins VALUES(@id,@sal,@wt,@wh)", conn);
                    c.Parameters.AddWithValue("@id", id);
                    c.Parameters.AddWithValue("@sal", a.Salary);
                    c.Parameters.AddWithValue("@wt", a.WorkType);
                    c.Parameters.AddWithValue("@wh", a.WorkingHours);
                    c.ExecuteNonQuery();
                }
                else if (p is Student s)
                {
                    SqlCommand c = new SqlCommand("INSERT INTO students VALUES(@id,@s1,@s2,@s3)", conn);
                    c.Parameters.AddWithValue("@id", id);
                    c.Parameters.AddWithValue("@s1", s.Subject1);
                    c.Parameters.AddWithValue("@s2", s.Subject2);
                    c.Parameters.AddWithValue("@s3", s.Subject3);
                    c.ExecuteNonQuery();
                }
            }
        }

        public List<Person> GetAll()
        {
            List<Person> list = new List<Person>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM persons", conn);
                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    list.Add(new Person
                    {
                        Id = Convert.ToInt32(r["id"]),
                        Name = r["name"].ToString(),
                        Phone = r["phone"].ToString(),
                        Email = r["email"].ToString(),
                        Role = r["role"].ToString()
                    });
                }
            }

            return list;
        }

        public System.Data.DataTable GetByRole(string role)
        {
            System.Data.DataTable dt = new System.Data.DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "";

                if (role == "Admin")
                {
                    query = @"SELECT p.id, p.name, p.phone, p.email, p.role,
                             a.salary AS Salary,
                             a.work_type AS WorkType,
                             a.working_hours AS WorkHours
                      FROM persons p
                      JOIN admins a ON p.id = a.person_id";
                }
                else if (role == "Teacher")
                {
                    query = @"SELECT p.id, p.name, p.phone, p.email, p.role,
                             t.salary AS Salary,
                             t.subject1 AS Subject1,
                             t.subject2 AS Subject2
                      FROM persons p
                      JOIN teachers t ON p.id = t.person_id";
                }
                else if (role == "Student")
                {
                    query = @"SELECT p.id, p.name, p.phone, p.email, p.role,
                             s.subject1 AS Subject1,
                             s.subject2 AS Subject2,
                             s.subject3 AS Subject3
                      FROM persons p
                      JOIN students s ON p.id = s.person_id";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }

        public void Delete(int id, string role)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string table = role == "Teacher" ? "teachers" :
                               role == "Admin" ? "admins" : "students";

                new SqlCommand($"DELETE FROM {table} WHERE person_id=@id", conn)
                {
                    Parameters = { new SqlParameter("@id", id) }
                }.ExecuteNonQuery();

                new SqlCommand("DELETE FROM persons WHERE id=@id", conn)
                {
                    Parameters = { new SqlParameter("@id", id) }
                }.ExecuteNonQuery();
            }
        }

        public void Update(Person p)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 1. Update base table
                string q1 = "UPDATE persons SET name=@n, phone=@p, email=@e WHERE id=@id";
                SqlCommand c1 = new SqlCommand(q1, conn);

                c1.Parameters.AddWithValue("@n", p.Name);
                c1.Parameters.AddWithValue("@p", p.Phone);
                c1.Parameters.AddWithValue("@e", p.Email);
                c1.Parameters.AddWithValue("@id", p.Id);

                c1.ExecuteNonQuery();

                // 2. Update role table
                if (p is Admin a)
                {
                    string q = "UPDATE admins SET salary=@sal, work_type=@wt, working_hours=@wh WHERE person_id=@id";

                    SqlCommand c = new SqlCommand(q, conn);
                    c.Parameters.AddWithValue("@sal", a.Salary);
                    c.Parameters.AddWithValue("@wt", a.WorkType);
                    c.Parameters.AddWithValue("@wh", a.WorkingHours);
                    c.Parameters.AddWithValue("@id", p.Id);

                    c.ExecuteNonQuery();
                }
                else if (p is Teacher t)
                {
                    string q = "UPDATE teachers SET salary=@sal, subject1=@s1, subject2=@s2 WHERE person_id=@id";

                    SqlCommand c = new SqlCommand(q, conn);
                    c.Parameters.AddWithValue("@sal", t.Salary);
                    c.Parameters.AddWithValue("@s1", t.Subject1);
                    c.Parameters.AddWithValue("@s2", t.Subject2);
                    c.Parameters.AddWithValue("@id", p.Id);

                    c.ExecuteNonQuery();
                }
                else if (p is Student s)
                {
                    string q = "UPDATE students SET subject1=@s1, subject2=@s2, subject3=@s3 WHERE person_id=@id";

                    SqlCommand c = new SqlCommand(q, conn);
                    c.Parameters.AddWithValue("@s1", s.Subject1);
                    c.Parameters.AddWithValue("@s2", s.Subject2);
                    c.Parameters.AddWithValue("@s3", s.Subject3);
                    c.Parameters.AddWithValue("@id", p.Id);

                    c.ExecuteNonQuery();
                }
            }
        }



        public PersonController() { }
    } 
}
