namespace Database_project
{
    partial class patientlogin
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
            this.patientpasstxt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.patientloginbtn = new System.Windows.Forms.Button();
            this.patientusernamtxt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.patientsignup = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // patientpasstxt
            // 
            this.patientpasstxt.Location = new System.Drawing.Point(90, 59);
            this.patientpasstxt.Name = "patientpasstxt";
            this.patientpasstxt.Size = new System.Drawing.Size(169, 20);
            this.patientpasstxt.TabIndex = 10;
            this.patientpasstxt.UseSystemPasswordChar = true;
            this.patientpasstxt.TextChanged += new System.EventHandler(this.patientpasstxt_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(-1, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 19);
            this.label3.TabIndex = 14;
            this.label3.Text = "Password";
            // 
            // patientloginbtn
            // 
            this.patientloginbtn.BackColor = System.Drawing.Color.Transparent;
            this.patientloginbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.patientloginbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.patientloginbtn.Location = new System.Drawing.Point(12, 101);
            this.patientloginbtn.Name = "patientloginbtn";
            this.patientloginbtn.Size = new System.Drawing.Size(88, 35);
            this.patientloginbtn.TabIndex = 12;
            this.patientloginbtn.Text = "Login";
            this.patientloginbtn.UseVisualStyleBackColor = false;
            this.patientloginbtn.Click += new System.EventHandler(this.patientloginbtn_Click);
            // 
            // patientusernamtxt
            // 
            this.patientusernamtxt.Location = new System.Drawing.Point(90, 10);
            this.patientusernamtxt.Name = "patientusernamtxt";
            this.patientusernamtxt.Size = new System.Drawing.Size(169, 20);
            this.patientusernamtxt.TabIndex = 9;
            this.patientusernamtxt.TextChanged += new System.EventHandler(this.patientusernamtxt_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(-1, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 19);
            this.label2.TabIndex = 13;
            this.label2.Text = "User Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(547, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 22);
            this.label1.TabIndex = 11;
            this.label1.Text = "Hospital Management System";
            // 
            // patientsignup
            // 
            this.patientsignup.BackColor = System.Drawing.Color.Transparent;
            this.patientsignup.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.patientsignup.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.patientsignup.Location = new System.Drawing.Point(122, 110);
            this.patientsignup.Name = "patientsignup";
            this.patientsignup.Size = new System.Drawing.Size(88, 35);
            this.patientsignup.TabIndex = 16;
            this.patientsignup.Text = "Sign up";
            this.patientsignup.UseVisualStyleBackColor = false;
            this.patientsignup.Click += new System.EventHandler(this.patientsignup_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Database_project.Properties.Resources.p1;
            this.pictureBox1.Location = new System.Drawing.Point(295, 58);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(493, 329);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            // 
            // patientlogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumTurquoise;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.patientsignup);
            this.Controls.Add(this.patientpasstxt);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.patientloginbtn);
            this.Controls.Add(this.patientusernamtxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "patientlogin";
            this.Text = "patientlogin";
            this.Load += new System.EventHandler(this.patientlogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox patientpasstxt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button patientloginbtn;
        private System.Windows.Forms.TextBox patientusernamtxt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button patientsignup;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}