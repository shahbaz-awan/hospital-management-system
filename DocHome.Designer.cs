namespace Database_project
{
    partial class DocHome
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
            this.DocChkProbtn = new System.Windows.Forms.Button();
            this.viewRecord = new System.Windows.Forms.Button();
            this.mngAppointment = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // DocChkProbtn
            // 
            this.DocChkProbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.DocChkProbtn.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DocChkProbtn.Location = new System.Drawing.Point(-1, 47);
            this.DocChkProbtn.Name = "DocChkProbtn";
            this.DocChkProbtn.Size = new System.Drawing.Size(119, 38);
            this.DocChkProbtn.TabIndex = 0;
            this.DocChkProbtn.Text = "Check Profile";
            this.DocChkProbtn.UseVisualStyleBackColor = false;
            this.DocChkProbtn.Click += new System.EventHandler(this.DocChkProbtn_Click);
            // 
            // viewRecord
            // 
            this.viewRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.viewRecord.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewRecord.Location = new System.Drawing.Point(-1, 162);
            this.viewRecord.Name = "viewRecord";
            this.viewRecord.Size = new System.Drawing.Size(139, 55);
            this.viewRecord.TabIndex = 1;
            this.viewRecord.Text = "View Medical Record";
            this.viewRecord.UseVisualStyleBackColor = false;
            this.viewRecord.Click += new System.EventHandler(this.viewRecord_Click);
            // 
            // mngAppointment
            // 
            this.mngAppointment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.mngAppointment.Font = new System.Drawing.Font("Microsoft PhagsPa", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mngAppointment.Location = new System.Drawing.Point(-1, 280);
            this.mngAppointment.Name = "mngAppointment";
            this.mngAppointment.Size = new System.Drawing.Size(119, 55);
            this.mngAppointment.TabIndex = 2;
            this.mngAppointment.Text = "Manage Appointment";
            this.mngAppointment.UseVisualStyleBackColor = false;
            this.mngAppointment.Click += new System.EventHandler(this.mngAppointment_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Database_project.Properties.Resources.p3;
            this.pictureBox1.Location = new System.Drawing.Point(288, 58);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(408, 277);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // DocHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.mngAppointment);
            this.Controls.Add(this.viewRecord);
            this.Controls.Add(this.DocChkProbtn);
            this.Name = "DocHome";
            this.Text = "DocHome";
            this.Load += new System.EventHandler(this.DocHome_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button DocChkProbtn;
        private System.Windows.Forms.Button viewRecord;
        private System.Windows.Forms.Button mngAppointment;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}