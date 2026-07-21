namespace Database_project
{
    partial class DashBoard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.patientlabel = new System.Windows.Forms.Label();
            this.doctorslabel = new System.Windows.Forms.Label();
            this.appointmentslabel = new System.Windows.Forms.Label();
            this.customerSupportlabel = new System.Windows.Forms.Label();
            this.receptionistlabel = new System.Windows.Forms.Label();
            this.homebtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // patientlabel
            // 
            this.patientlabel.AutoSize = true;
            this.patientlabel.Location = new System.Drawing.Point(101, 55);
            this.patientlabel.Name = "patientlabel";
            this.patientlabel.Size = new System.Drawing.Size(35, 13);
            this.patientlabel.TabIndex = 1;
            this.patientlabel.Text = "label1";
            this.patientlabel.Click += new System.EventHandler(this.patientlabel_Click);
            // 
            // doctorslabel
            // 
            this.doctorslabel.AutoSize = true;
            this.doctorslabel.Location = new System.Drawing.Point(101, 163);
            this.doctorslabel.Name = "doctorslabel";
            this.doctorslabel.Size = new System.Drawing.Size(35, 13);
            this.doctorslabel.TabIndex = 3;
            this.doctorslabel.Text = "label2";
            this.doctorslabel.Click += new System.EventHandler(this.doctorslabel_Click);
            // 
            // appointmentslabel
            // 
            this.appointmentslabel.AutoSize = true;
            this.appointmentslabel.Location = new System.Drawing.Point(101, 287);
            this.appointmentslabel.Name = "appointmentslabel";
            this.appointmentslabel.Size = new System.Drawing.Size(35, 13);
            this.appointmentslabel.TabIndex = 5;
            this.appointmentslabel.Text = "label3";
            this.appointmentslabel.Click += new System.EventHandler(this.appointmentslabel_Click);
            // 
            // customerSupportlabel
            // 
            this.customerSupportlabel.AutoSize = true;
            this.customerSupportlabel.Location = new System.Drawing.Point(294, 55);
            this.customerSupportlabel.Name = "customerSupportlabel";
            this.customerSupportlabel.Size = new System.Drawing.Size(35, 13);
            this.customerSupportlabel.TabIndex = 7;
            this.customerSupportlabel.Text = "label4";
            this.customerSupportlabel.Click += new System.EventHandler(this.customerSupportlabel_Click);
            // 
            // receptionistlabel
            // 
            this.receptionistlabel.AutoSize = true;
            this.receptionistlabel.Location = new System.Drawing.Point(294, 152);
            this.receptionistlabel.Name = "receptionistlabel";
            this.receptionistlabel.Size = new System.Drawing.Size(35, 13);
            this.receptionistlabel.TabIndex = 9;
            this.receptionistlabel.Text = "label5";
            this.receptionistlabel.Click += new System.EventHandler(this.receptionistlabel_Click);
            // 
            // homebtn
            // 
            this.homebtn.BackColor = System.Drawing.Color.CadetBlue;
            this.homebtn.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homebtn.Location = new System.Drawing.Point(399, 172);
            this.homebtn.Name = "homebtn";
            this.homebtn.Size = new System.Drawing.Size(354, 28);
            this.homebtn.TabIndex = 11;
            this.homebtn.Text = "Back";
            this.homebtn.UseVisualStyleBackColor = false;
            this.homebtn.Click += new System.EventHandler(this.homebtn_Click);
            // 
            // DashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.ClientSize = new System.Drawing.Size(800, 390);
            this.Controls.Add(this.homebtn);
            this.Controls.Add(this.receptionistlabel);
            this.Controls.Add(this.customerSupportlabel);
            this.Controls.Add(this.appointmentslabel);
            this.Controls.Add(this.doctorslabel);
            this.Controls.Add(this.patientlabel);
            this.Name = "DashBoard";
            this.Text = "DashBoard";
            this.Load += new System.EventHandler(this.DashBoard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label patientlabel;
        private System.Windows.Forms.Label doctorslabel;
        private System.Windows.Forms.Label appointmentslabel;
        private System.Windows.Forms.Label customerSupportlabel;
        private System.Windows.Forms.Label receptionistlabel;
        private System.Windows.Forms.Button homebtn;
    }
}