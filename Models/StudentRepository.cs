using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;

namespace StudentCRUDMVC.Models
{
    public class StudentRepository
    {
        string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();

        public void AddStudent(StudentModel obj)
        {
            SqlConnection con = new SqlConnection(constr);

            try
            {
                con.Open();
                SqlCommand com = new SqlCommand("sp_add", con);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@Id", obj.Id);
                com.Parameters.AddWithValue("@Name", obj.Name);
                com.Parameters.AddWithValue("@Roll_No", obj.Roll_No);
                com.Parameters.AddWithValue("@Course", obj.Course);
                com.Parameters.AddWithValue("@Marks", obj.Marks);
                com.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Record allready exists");
            }
            finally
            {
                con.Close();
            }
        }
        //public List<StudentModel> GetAllStudents()
        //{
        //    SqlConnection con = new SqlConnection(constr);
        //    List<StudentModel> obj = new List<StudentModel>();
        //    SqlCommand com = new SqlCommand("sp_View", con);
        //    com.CommandType = CommandType.StoredProcedure;
        //    SqlDataAdapter da = new SqlDataAdapter(com);
        //    DataTable dt = new DataTable();
        //    con.Open();
        //    da.Fill(dt);
        //    con.Close();
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        obj.Add(new StudentModel()
        //        {
        //            Id = Convert.ToInt32(dr["ID"]),
        //            Name = Convert.ToString(dr["Name"]),
        //  f          Roll_No = Convert.ToInt32(dr["Roll_No"]),
        //            Course = Convert.ToString(dr["Course"]),
        //            Marks = Convert.ToInt32(dr["Marks"])
        //        });
        //    }
        //    return obj;

        //}

        public List<StudentModel> GetAllStudents()
        {
            SqlConnection con = new SqlConnection(constr);
            List<StudentModel> obj = new List<StudentModel>();
            SqlCommand com = new SqlCommand("sp_View", con);
            com.CommandType = CommandType.StoredProcedure;
            // SqlDataAdapter da = new SqlDataAdapter(com);
            //DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Student", con);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();
            foreach (DataRow dr in dt.Rows)
            {
                obj.Add(new StudentModel()
                {
                    Id = Convert.ToInt32(dr["ID"]),
                    Name = Convert.ToString(dr["Name"]),
                    Roll_No = Convert.ToInt32(dr["Roll_No"]),
                    Course = Convert.ToString(dr["Course"]),
                    Marks = Convert.ToInt32(dr["Marks"])

                });
                    
            }
            return obj;

         }
        public void UpdateStudent(StudentModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("sp_update", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Id", obj.Id);
            com.Parameters.AddWithValue("@Name", obj.Name);
            com.Parameters.AddWithValue("@Roll_No", obj.Roll_No);
            com.Parameters.AddWithValue("@Course", obj.Course);
            com.Parameters.AddWithValue("@Marks", obj.Marks);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }
       
    public void DeleteStudent(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand com = new SqlCommand("sp_Delete", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Id", id);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }
    }
}