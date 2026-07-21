namespace Database_project
{
    partial class DocmngAppointment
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
            this.homebtn = new System.Windows.Forms.Button();
            this.AppointmentdataGrid = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.statusBox = new System.Windows.Forms.ComboBox();
            this.updatebtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.AppointmentdataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // homebtn
            // 
            this.homebtn.BackColor = System.Drawing.Color.Honeydew;
            this.homebtn.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homebtn.Location = new System.Drawing.Point(723, 365);
            this.homebtn.Name = "homebtn";
            this.homebtn.Size = new System.Drawing.Size(75, 29);
            this.homebtn.TabIndex = 3;
            this.homebtn.Text = "Home";
            this.homebtn.UseVisualStyleBackColor = false;
            this.homebtn.Click += new System.EventHandler(this.homebtn_Click);
            // 
            // AppointmentdataGrid
            // 
            this.AppointmentdataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.AppointmentdataGrid.Location = new System.Drawing.Point(-5, 244);
            this.AppointmentdataGrid.Name = "AppointmentdataGrid";
            this.AppointmentdataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.AppointmentdataGrid.Size = new System.Drawing.Size(590, 150);
            this.AppointmentdataGrid.TabIndex = 2;
            this.AppointmentdataGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.AppointmentdataGrid_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 17);
            this.label1.TabIndex = 4;
            this.label1.Text = "CHECK STATUS";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // statusBox
            // 
            this.statusBox.FormattingEnabled = true;
            this.statusBox.Items.AddRange(new object[] {
            "Pending",
            "Attended"});
            this.statusBox.Location = new System.Drawing.Point(135, 11);
            this.statusBox.Name = "statusBox";
            this.statusBox.Size = new System.Drawing.Size(146, 21);
            this.statusBox.TabIndex = 5;
            // 
            // updatebtn
            // 
            this.updatebtn.BackColor = System.Drawing.Color.Honeydew;
            this.updatebtn.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updatebtn.Location = new System.Drawing.Point(642, 365);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(75, 29);
            this.updatebtn.TabIndex = 6;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = false;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // DocmngAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(800, 391);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.statusBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.homebtn);
            this.Controls.Add(this.AppointmentdataGrid);
            this.Name = "DocmngAppointment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DocmngAppointment";
            this.Load += new System.EventHandler(this.DocmngAppointment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.AppointmentdataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button homebtn;
        private System.Windows.Forms.DataGridView AppointmentdataGrid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox statusBox;
        private System.Windows.Forms.Button updatebtn;
    }
}