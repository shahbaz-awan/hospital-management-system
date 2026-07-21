namespace Database_project
{
    partial class PatientAppointment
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
            this.appointstatus = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.homebtn = new System.Windows.Forms.Button();
            this.BookAppointmentBtn = new System.Windows.Forms.Button();
            this.appointmentDate = new System.Windows.Forms.DateTimePicker();
            this.appointmentTime = new System.Windows.Forms.TextBox();
            this.doctorEmail = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // appointstatus
            // 
            this.appointstatus.FormattingEnabled = true;
            this.appointstatus.Items.AddRange(new object[] {
            "Pending",
            "Attended"});
            this.appointstatus.Location = new System.Drawing.Point(158, 213);
            this.appointstatus.Name = "appointstatus";
            this.appointstatus.Size = new System.Drawing.Size(160, 21);
            this.appointstatus.TabIndex = 27;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 17);
            this.label5.TabIndex = 26;
            this.label5.Text = "Appointment Status";
            // 
            // homebtn
            // 
            this.homebtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.homebtn.Font = new System.Drawing.Font("Microsoft PhagsPa", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homebtn.Location = new System.Drawing.Point(716, 423);
            this.homebtn.Name = "homebtn";
            this.homebtn.Size = new System.Drawing.Size(85, 27);
            this.homebtn.TabIndex = 24;
            this.homebtn.Text = "MAIN";
            this.homebtn.UseVisualStyleBackColor = false;
            this.homebtn.Click += new System.EventHandler(this.homebtn_Click);
            // 
            // BookAppointmentBtn
            // 
            this.BookAppointmentBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BookAppointmentBtn.Font = new System.Drawing.Font("Microsoft PhagsPa", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BookAppointmentBtn.Location = new System.Drawing.Point(553, 423);
            this.BookAppointmentBtn.Name = "BookAppointmentBtn";
            this.BookAppointmentBtn.Size = new System.Drawing.Size(157, 27);
            this.BookAppointmentBtn.TabIndex = 23;
            this.BookAppointmentBtn.Text = "Book Appointment";
            this.BookAppointmentBtn.UseVisualStyleBackColor = false;
            this.BookAppointmentBtn.Click += new System.EventHandler(this.BookAppointmentBtn_Click);
            // 
            // appointmentDate
            // 
            this.appointmentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.appointmentDate.Location = new System.Drawing.Point(158, 88);
            this.appointmentDate.Name = "appointmentDate";
            this.appointmentDate.Size = new System.Drawing.Size(160, 20);
            this.appointmentDate.TabIndex = 22;
            // 
            // appointmentTime
            // 
            this.appointmentTime.Location = new System.Drawing.Point(158, 159);
            this.appointmentTime.Name = "appointmentTime";
            this.appointmentTime.Size = new System.Drawing.Size(160, 20);
            this.appointmentTime.TabIndex = 21;
            // 
            // doctorEmail
            // 
            this.doctorEmail.Location = new System.Drawing.Point(158, 32);
            this.doctorEmail.Name = "doctorEmail";
            this.doctorEmail.Size = new System.Drawing.Size(160, 20);
            this.doctorEmail.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 17);
            this.label4.TabIndex = 18;
            this.label4.Text = "Doctor Email";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 17);
            this.label3.TabIndex = 17;
            this.label3.Text = "Appointment Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 17);
            this.label2.TabIndex = 16;
            this.label2.Text = "Appointment Time";
            // 
            // PatientAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.appointstatus);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.homebtn);
            this.Controls.Add(this.BookAppointmentBtn);
            this.Controls.Add(this.appointmentDate);
            this.Controls.Add(this.appointmentTime);
            this.Controls.Add(this.doctorEmail);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Name = "PatientAppointment";
            this.Text = "PatientAppointment";
            this.Load += new System.EventHandler(this.PatientAppointment_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox appointstatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button homebtn;
        private System.Windows.Forms.Button BookAppointmentBtn;
        private System.Windows.Forms.DateTimePicker appointmentDate;
        private System.Windows.Forms.TextBox appointmentTime;
        private System.Windows.Forms.TextBox doctorEmail;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}