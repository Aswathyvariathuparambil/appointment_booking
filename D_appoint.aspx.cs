using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace appointment_booking
{
    public partial class D_appoint : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }




        [WebMethod]
        public static int Save(string name1, string email1, string mob1, string age1, string specialization1,string Dname1,string date1, string note1)
        {
            {
                #region dbsave

                int retVal = 0;
                string connectionString = ConfigurationManager.ConnectionStrings["constar"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    // Updated query to include gender

                    string ren = "INSERT INTO details (Name,Email,Phone,Age,Specialization,Doctor,Date,Notes) output INSERTED.AppointID VALUES('" + name1 + "', '" + email1 + "', '" + mob1 + "','" + age1 + "','" + specialization1 + "','" + Dname1 + "','" + date1 + "','" + note1 + "')";

                    using (SqlCommand cmd = new SqlCommand(ren, con))
                    {
                        con.Open();
                        retVal = (int)cmd.ExecuteScalar();
                        con.Close();
                    }
                }
                #endregion
                return retVal;
            }
        }




        [WebMethod]
        public static Dictionary<string, List<ListItem>> GetDropdown()
        {
            Dictionary<string, List<ListItem>> dropdownData = new Dictionary<string, List<ListItem>>();

            List<ListItem> districts = new List<ListItem>();
            string constr = ConfigurationManager.ConnectionStrings["constar"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();

                List<ListItem> specialization = new List<ListItem>();
                using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT Specialization , Specialize_id FROM Specialization", con))
                {
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            specialization.Add(new ListItem
                            {
                                Value = sdr["Specialize_id"].ToString(),
                                Text = sdr["Specialization"].ToString()
                            });
                        }
                    }
                }
                dropdownData.Add("special", specialization);

                con.Close();
            }
            return dropdownData;
        }








        [WebMethod]
        public static Dictionary<string, List<ListItem>> GetDropdown1()
        {
            Dictionary<string, List<ListItem>> dropdownData1 = new Dictionary<string, List<ListItem>>();


            string constr = ConfigurationManager.ConnectionStrings["constar"].ConnectionString;
            using (SqlConnection con1 = new SqlConnection(constr))
            {
                con1.Open();
                
                List<ListItem> Dname = new List<ListItem>();
                using (SqlCommand cmd1 = new SqlCommand("SELECT DISTINCT Doctor , Doctor_id FROM Doctor", con1))
                {
                    using (SqlDataReader sdr1 = cmd1.ExecuteReader())
                    {
                        while (sdr1.Read())
                        {
                            Dname.Add(new ListItem
                            {
                                Value = sdr1["Doctor_id"].ToString(),
                                Text = sdr1["Doctor"].ToString()
                            });
                        }
                    }
                }
                dropdownData1.Add("Dname", Dname);

                con1.Close();
            }
            return dropdownData1;
        }








        [WebMethod]
        public static string tbl_Show_Enquiry()
        {
            string constr = ConfigurationManager.ConnectionStrings["constar"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT  details.AppointID, details.Name, details.Email, details.Phone, details.Age, details.Date, details.Notes, Doctor.Doctor, Specialization.Specialization, Doctor.D_specialize FROM details INNER JOIN Specialization ON details.Specialization = Specialization.Specialize_id INNER JOIN Doctor ON details.Doctor = Doctor.Doctor_id ORDER BY details.Notes"))
                {
                    cmd.Connection = con;
                    DataSet ds = new DataSet();
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(ds, "enquiry");
                    }
                    return ds.GetXml();
                }
            }
        }







































    }
}