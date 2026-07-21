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
    public partial class DocmngAppointment : Form
    {
        string temp;
        OracleConnection con;
        DataTable AppointmentTable;
        private string DocEmail;
        public DocmngAppointment(string docemail)
        {
            InitializeComponent();
            DocEmail = docemail;
        }

        private void DocmngAppointment_Load(object sender, EventArgs e)
        {
            string conStr = DbHelper.ConnectionString;
            con = new OracleConnection(conStr);


            AppointmentTable = new DataTable();
            // Add columns to DataTable to match Doctor table in the database
            AppointmentTable.Columns.Add("Appointment ID");
            AppointmentTable.Columns.Add("Patient Email");
            AppointmentTable.Columns.Add("Doctor Email");
            AppointmentTable.Columns.Add("Appointment Date", typeof(DateTime));
            AppointmentTable.Columns.Add("Appointment Time");
            AppointmentTable.Columns.Add("Appointment Status");

            // Bind DataTable to DataGridView in each tab
            AppointmentdataGrid.DataSource = AppointmentTable;
            // Fetch existing data from the database and display in DataGridView
            FillDataGridView();

        }

        private void FillDataGridView()
        {
            try
            {
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }


                string query = "SELECT * FROM Appointment";
                OracleDataAdapter adapter = new OracleDataAdapter(query, con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                AppointmentTable.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    AppointmentTable.Rows.Add(row.ItemArray);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Fetching Data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (con.State != ConnectionState.Open)
            {
                try
                {
                    con.Open();
                    // Define the SQL query for updating the Doctor record
                    string query = "UPDATE Appointment SET Appointment_Status=:status WHERE Appointment_ID=:appid";

                    // Create a new OracleCommand object with the SQL query and the connection
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {

                        // Set parameter values using the TextBox and ComboBox values
                        cmd.Parameters.Add("appid", OracleDbType.Int32).Value = temp;
                        cmd.Parameters.Add("status", OracleDbType.Varchar2).Value = statusBox.SelectedItem.ToString();
                        


                        // MessageBox.Show(docEmail.Text);
                        // Execute the update operation
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Updated Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh DataGridView to reflect the changes
                            FillDataGridView();
                        }
                        else
                        {
                            MessageBox.Show("No records were updated", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Updating Record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // Close the connection after updating
                    con.Close();
                }
            }
        }

        private void AppointmentdataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            temp = AppointmentdataGrid.SelectedRows[0].Cells[0].Value.ToString();
            statusBox.Text = AppointmentdataGrid.SelectedRows[0].Cells[5].Value.ToString();
        }

        private void homebtn_Click(object sender, EventArgs e)
        {
            DocHome docHome = new DocHome(DocEmail);
            docHome.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
