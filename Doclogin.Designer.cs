namespace Database_project
{
    partial class Doclogin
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
            this.Docpasstxt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Docloginbtn = new System.Windows.Forms.Button();
            this.Docusernamtxt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Docpasstxt
            // 
            this.Docpasstxt.Location = new System.Drawing.Point(134, 61);
            this.Docpasstxt.Name = "Docpasstxt";
            this.Docpasstxt.Size = new System.Drawing.Size(169, 20);
            this.Docpasstxt.TabIndex = 18;
            this.Docpasstxt.UseSystemPasswordChar = true;
            this.Docpasstxt.TextChanged += new System.EventHandler(this.Docpasstxt_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 19);
            this.label3.TabIndex = 22;
            this.label3.Text = "Password";
            // 
            // Docloginbtn
            // 
            this.Docloginbtn.BackColor = System.Drawing.Color.Transparent;
            this.Docloginbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Docloginbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Docloginbtn.Location = new System.Drawing.Point(46, 113);
            this.Docloginbtn.Name = "Docloginbtn";
            this.Docloginbtn.Size = new System.Drawing.Size(122, 35);
            this.Docloginbtn.TabIndex = 20;
            this.Docloginbtn.Text = "Login";
            this.Docloginbtn.UseVisualStyleBackColor = false;
            this.Docloginbtn.Click += new System.EventHandler(this.Docloginbtn_Click);
            // 
            // Docusernamtxt
            // 
            this.Docusernamtxt.Location = new System.Drawing.Point(134, 12);
            this.Docusernamtxt.Name = "Docusernamtxt";
            this.Docusernamtxt.Size = new System.Drawing.Size(169, 20);
            this.Docusernamtxt.TabIndex = 17;
            this.Docusernamtxt.TextChanged += new System.EventHandler(this.Docusernamtxt_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 19);
            this.label2.TabIndex = 21;
            this.label2.Text = "User Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(535, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 22);
            this.label1.TabIndex = 19;
            this.label1.Text = "Hospital Management System";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Database_project.Properties.Resources.d1;
            this.pictureBox1.Location = new System.Drawing.Point(309, 34);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(488, 305);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 23;
            this.pictureBox1.TabStop = false;
            // 
            // Doclogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Docpasstxt);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Docloginbtn);
            this.Controls.Add(this.Docusernamtxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Doclogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doclogin";
            this.Load += new System.EventHandler(this.Doclogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox Docpasstxt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Docloginbtn;
        private System.Windows.Forms.TextBox Docusernamtxt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}