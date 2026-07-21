namespace Database_project
{
    partial class mainpage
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
            this.adminbtn = new System.Windows.Forms.Button();
            this.patientbtn = new System.Windows.Forms.Button();
            this.docbtn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // adminbtn
            // 
            this.adminbtn.BackColor = System.Drawing.Color.Yellow;
            this.adminbtn.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adminbtn.Location = new System.Drawing.Point(-1, 25);
            this.adminbtn.Name = "adminbtn";
            this.adminbtn.Size = new System.Drawing.Size(184, 31);
            this.adminbtn.TabIndex = 0;
            this.adminbtn.Text = "Admin";
            this.adminbtn.UseVisualStyleBackColor = false;
            this.adminbtn.Click += new System.EventHandler(this.adminbtn_Click);
            // 
            // patientbtn
            // 
            this.patientbtn.BackColor = System.Drawing.Color.Aquamarine;
            this.patientbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.patientbtn.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.patientbtn.Location = new System.Drawing.Point(-1, 215);
            this.patientbtn.Name = "patientbtn";
            this.patientbtn.Size = new System.Drawing.Size(184, 31);
            this.patientbtn.TabIndex = 1;
            this.patientbtn.Text = "Patient";
            this.patientbtn.UseVisualStyleBackColor = false;
            this.patientbtn.Click += new System.EventHandler(this.patientbtn_Click);
            // 
            // docbtn
            // 
            this.docbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.docbtn.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.docbtn.Location = new System.Drawing.Point(-1, 145);
            this.docbtn.Name = "docbtn";
            this.docbtn.Size = new System.Drawing.Size(184, 31);
            this.docbtn.TabIndex = 2;
            this.docbtn.Text = "Doctor";
            this.docbtn.UseVisualStyleBackColor = false;
            this.docbtn.Click += new System.EventHandler(this.docbtn_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button1.Font = new System.Drawing.Font("Tempus Sans ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(-1, 76);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(184, 31);
            this.button1.TabIndex = 4;
            this.button1.Text = "Receptionist";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Database_project.Properties.Resources.main1;
            this.pictureBox1.Location = new System.Drawing.Point(201, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(587, 413);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // mainpage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OliveDrab;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.docbtn);
            this.Controls.Add(this.patientbtn);
            this.Controls.Add(this.adminbtn);
            this.Name = "mainpage";
            this.Text = "mainpage";
            this.Load += new System.EventHandler(this.mainpage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button adminbtn;
        private System.Windows.Forms.Button patientbtn;
        private System.Windows.Forms.Button docbtn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

