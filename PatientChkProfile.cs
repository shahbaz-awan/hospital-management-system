using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Database_project
{
    public partial class PatientChkProfile : Form
    {
        OracleConnection con;
        private string Patientemail;
        public PatientChkProfile(string patientemail)
        {
            InitializeComponent();
            Patientemail = patientemail;
        }

        private void PatientChkProfile_Load(object sender, EventArgs e)
        {
            string conStr = DbHelper.ConnectionString;
            con = new OracleConnection(conStr);
        }

        private void viewtab_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                // wrtiting query
                string InsertDate = "SELECT * FROM Patient WHERE Email=:email";
                // Create a new OracleCommand object with the SQL query and the connection.
                using (OracleCommand cmd = new OracleCommand(InsertDate, con))
                {
                    cmd.Parameters.Add("email", OracleDbType.Varchar2).Value = Patientemail;

                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Retrieve admin details from the database
                            string docName = reader["Name"].ToString();
                            string docCnic = reader["CNIC"].ToString();
                            string docage = reader["Age"].ToString();
                            string docgen = reader["Gender"].ToString();
                            string docdob = reader["DOB"].ToString();
                            string docaddress = reader["Address"].ToString();
                
                            string docemail = reader["Email"].ToString();
                            string docpass = reader["Password"].ToString();
                            namelable.Visible = true;
                            cniclable.Visible = true;
                            agelabel.Visible = true;
                            genlabel.Visible = true;
                            doblabel.Visible = true;
                            addresslabel.Visible = true;

                            emailLable.Visible = true;
                            passlabel.Visible = true;

                            //showing data in labels
                            // MessageBox.Show("Admin Name: " + adminName);
                            namelable.Text = docName;
                            cniclable.Text = docCnic;
                            agelabel.Text = docage;
                            genlabel.Text = docgen;
                            doblabel.Text = docdob;
                            addresslabel.Text = docaddress;
                          
                            emailLable.Text = docemail;
                            passlabel.Text = docpass;

                        }
                        else
                        {
                            MessageBox.Show("Doctor not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Connecting: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        private void edittab_Click(object sender, EventArgs e)
        {

        }

        private void update_Click(object sender, EventArgs e)
        {
            if (nametxt.Text == "" ||
                cnictxt.Text == "" ||
                agetxt.Text == "" ||
                genbox.SelectedIndex == -1 ||
                dob.Value == DateTime.MinValue ||
                addresstxt.Text == "" ||
                passtxt.Text == ""

                )
            {
                MessageBox.Show("Please Fill all Fields or a valid Email", "Failure", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    con.Open();
                    string query = "UPDATE Patient SET Name=:name, CNIC=:cnic, Age=:age, Gender=:gen, DOB=:dob, Address=:address,  Password=:password WHERE Email=:OldEmail";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add("name", OracleDbType.Varchar2).Value = nametxt.Text;
                        cmd.Parameters.Add("cnic", OracleDbType.Varchar2).Value = cnictxt.Text;
                        cmd.Parameters.Add("age", OracleDbType.Int32).Value = agetxt.Text;
                        cmd.Parameters.Add("gen", OracleDbType.Varchar2).Value = genbox.SelectedItem.ToString();
                        cmd.Parameters.Add("dob", OracleDbType.Date).Value = dob.Value.Date;
                        cmd.Parameters.Add("address", OracleDbType.Varchar2).Value = addresstxt.Text;
     
                        cmd.Parameters.Add("password", OracleDbType.Varchar2).Value = passtxt.Text;
                        cmd.Parameters.Add("OldEmail", OracleDbType.Varchar2).Value = Patientemail;

                        int rowsUpdated = cmd.ExecuteNonQuery();
                        if (rowsUpdated > 0)
                        {
                            // Update successful
                            MessageBox.Show("Patient profile updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Update admin details labels
                            //namelable.Text = nametxt.Text;
                            //EmailLable.Text = emailtxt.Text;
                            //passlabel.Text = passtxt.Text;
                        }
                        else
                        {
                            MessageBox.Show("Failed to update admin profile.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating admin profile: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    con.Close();
                }

                //// Switch back to view mode
                //namelable.Visible = true;
                //EmailLable.Visible = true;
                //passlabel.Visible = true;

                //nametxt.Visible = false;
                //emailtxt.Visible = false;
                //passtxt.Visible = false;

                //// Show the "Edit Profile" tab
                //editprofiletab.Visible = true;

                //// Hide the "Save Changes" button
                //submitbtn.Visible = false;
            }
        }

        private void Dochomebtn_Click(object sender, EventArgs e)
        {
            patientHome pathome = new patientHome(Patientemail);
            pathome.Show();
            this.Hide();
        }

        private void agetxt_TextChanged(object sender, EventArgs e)
        {


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
