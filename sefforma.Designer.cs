namespace projekt1
{
    partial class sefforma
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxCreate;
        private System.Windows.Forms.GroupBox groupBoxProjects;
        private System.Windows.Forms.GroupBox groupBoxEmployees;
        private System.Windows.Forms.TextBox textBoxNaziv;
        private System.Windows.Forms.TextBox textBoxOpis;
        private System.Windows.Forms.ComboBox comboBoxRadnik;
        private System.Windows.Forms.Label labelNaziv;
        private System.Windows.Forms.Label labelOpis;
        private System.Windows.Forms.Label labelRadnik;
        private System.Windows.Forms.Button buttonAddProject;
        private System.Windows.Forms.ListBox listBoxProjects;
        private System.Windows.Forms.TextBox textBoxProjectInfo;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.ListBox listBoxFiles;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.Label labelFiles;
        private System.Windows.Forms.Label labelPreview;
        private System.Windows.Forms.TextBox textBoxNoviRadnikUsername;
        private System.Windows.Forms.TextBox textBoxNoviRadnikPassword;
        private System.Windows.Forms.Label labelNoviRadnikUsername;
        private System.Windows.Forms.Label labelNoviRadnikPassword;
        private System.Windows.Forms.Button buttonAddEmployee;
        private System.Windows.Forms.ListBox listBoxRadnici;
        private System.Windows.Forms.Label labelListaRadnika;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxCreate = new System.Windows.Forms.GroupBox();
            this.buttonAddProject = new System.Windows.Forms.Button();
            this.labelRadnik = new System.Windows.Forms.Label();
            this.labelOpis = new System.Windows.Forms.Label();
            this.labelNaziv = new System.Windows.Forms.Label();
            this.comboBoxRadnik = new System.Windows.Forms.ComboBox();
            this.textBoxOpis = new System.Windows.Forms.TextBox();
            this.textBoxNaziv = new System.Windows.Forms.TextBox();
            this.groupBoxEmployees = new System.Windows.Forms.GroupBox();
            this.labelListaRadnika = new System.Windows.Forms.Label();
            this.listBoxRadnici = new System.Windows.Forms.ListBox();
            this.buttonAddEmployee = new System.Windows.Forms.Button();
            this.labelNoviRadnikPassword = new System.Windows.Forms.Label();
            this.labelNoviRadnikUsername = new System.Windows.Forms.Label();
            this.textBoxNoviRadnikPassword = new System.Windows.Forms.TextBox();
            this.textBoxNoviRadnikUsername = new System.Windows.Forms.TextBox();
            this.groupBoxProjects = new System.Windows.Forms.GroupBox();
            this.labelPreview = new System.Windows.Forms.Label();
            this.pictureBoxPreview = new System.Windows.Forms.PictureBox();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.labelFiles = new System.Windows.Forms.Label();
            this.listBoxFiles = new System.Windows.Forms.ListBox();
            this.labelInfo = new System.Windows.Forms.Label();
            this.textBoxProjectInfo = new System.Windows.Forms.TextBox();
            this.listBoxProjects = new System.Windows.Forms.ListBox();
            this.groupBoxCreate.SuspendLayout();
            this.groupBoxEmployees.SuspendLayout();
            this.groupBoxProjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).BeginInit();
            this.SuspendLayout();
           
            this.groupBoxCreate.Controls.Add(this.buttonAddProject);
            this.groupBoxCreate.Controls.Add(this.labelRadnik);
            this.groupBoxCreate.Controls.Add(this.labelOpis);
            this.groupBoxCreate.Controls.Add(this.labelNaziv);
            this.groupBoxCreate.Controls.Add(this.comboBoxRadnik);
            this.groupBoxCreate.Controls.Add(this.textBoxOpis);
            this.groupBoxCreate.Controls.Add(this.textBoxNaziv);
            this.groupBoxCreate.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCreate.Name = "groupBoxCreate";
            this.groupBoxCreate.Size = new System.Drawing.Size(332, 262);
            this.groupBoxCreate.TabIndex = 0;
            this.groupBoxCreate.TabStop = false;
            this.groupBoxCreate.Text = "Dodavanje projekta";
         
            this.buttonAddProject.Location = new System.Drawing.Point(20, 215);
            this.buttonAddProject.Name = "buttonAddProject";
            this.buttonAddProject.Size = new System.Drawing.Size(291, 32);
            this.buttonAddProject.TabIndex = 6;
            this.buttonAddProject.Text = "Dodaj projekt";
            this.buttonAddProject.UseVisualStyleBackColor = true;
            this.buttonAddProject.Click += new System.EventHandler(this.buttonAddProject_Click);
           
            this.labelRadnik.AutoSize = true;
            this.labelRadnik.Location = new System.Drawing.Point(17, 169);
            this.labelRadnik.Name = "labelRadnik";
            this.labelRadnik.Size = new System.Drawing.Size(97, 13);
            this.labelRadnik.TabIndex = 5;
            this.labelRadnik.Text = "Dodijeljeni radnik:";
          
            this.labelOpis.AutoSize = true;
            this.labelOpis.Location = new System.Drawing.Point(17, 71);
            this.labelOpis.Name = "labelOpis";
            this.labelOpis.Size = new System.Drawing.Size(31, 13);
            this.labelOpis.TabIndex = 4;
            this.labelOpis.Text = "Opis:";
         
            this.labelNaziv.AutoSize = true;
            this.labelNaziv.Location = new System.Drawing.Point(17, 28);
            this.labelNaziv.Name = "labelNaziv";
            this.labelNaziv.Size = new System.Drawing.Size(37, 13);
            this.labelNaziv.TabIndex = 3;
            this.labelNaziv.Text = "Naziv:";
           
            this.comboBoxRadnik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRadnik.FormattingEnabled = true;
            this.comboBoxRadnik.Location = new System.Drawing.Point(20, 185);
            this.comboBoxRadnik.Name = "comboBoxRadnik";
            this.comboBoxRadnik.Size = new System.Drawing.Size(291, 21);
            this.comboBoxRadnik.TabIndex = 2;
          
            this.textBoxOpis.Location = new System.Drawing.Point(20, 87);
            this.textBoxOpis.Multiline = true;
            this.textBoxOpis.Name = "textBoxOpis";
            this.textBoxOpis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOpis.Size = new System.Drawing.Size(291, 71);
            this.textBoxOpis.TabIndex = 1;
         
            this.textBoxNaziv.Location = new System.Drawing.Point(20, 44);
            this.textBoxNaziv.Name = "textBoxNaziv";
            this.textBoxNaziv.Size = new System.Drawing.Size(291, 20);
            this.textBoxNaziv.TabIndex = 0;
         
            this.groupBoxEmployees.Controls.Add(this.labelListaRadnika);
            this.groupBoxEmployees.Controls.Add(this.listBoxRadnici);
            this.groupBoxEmployees.Controls.Add(this.buttonAddEmployee);
            this.groupBoxEmployees.Controls.Add(this.labelNoviRadnikPassword);
            this.groupBoxEmployees.Controls.Add(this.labelNoviRadnikUsername);
            this.groupBoxEmployees.Controls.Add(this.textBoxNoviRadnikPassword);
            this.groupBoxEmployees.Controls.Add(this.textBoxNoviRadnikUsername);
            this.groupBoxEmployees.Location = new System.Drawing.Point(12, 280);
            this.groupBoxEmployees.Name = "groupBoxEmployees";
            this.groupBoxEmployees.Size = new System.Drawing.Size(332, 284);
            this.groupBoxEmployees.TabIndex = 1;
            this.groupBoxEmployees.TabStop = false;
            this.groupBoxEmployees.Text = "Radnici";
       
            this.labelListaRadnika.AutoSize = true;
            this.labelListaRadnika.Location = new System.Drawing.Point(17, 119);
            this.labelListaRadnika.Name = "labelListaRadnika";
            this.labelListaRadnika.Size = new System.Drawing.Size(67, 13);
            this.labelListaRadnika.TabIndex = 6;
            this.labelListaRadnika.Text = "Lista radnika:";
     
            this.listBoxRadnici.FormattingEnabled = true;
            this.listBoxRadnici.Location = new System.Drawing.Point(20, 135);
            this.listBoxRadnici.Name = "listBoxRadnici";
            this.listBoxRadnici.Size = new System.Drawing.Size(291, 134);
            this.listBoxRadnici.TabIndex = 5;
        
            this.buttonAddEmployee.Location = new System.Drawing.Point(20, 86);
            this.buttonAddEmployee.Name = "buttonAddEmployee";
            this.buttonAddEmployee.Size = new System.Drawing.Size(291, 26);
            this.buttonAddEmployee.TabIndex = 4;
            this.buttonAddEmployee.Text = "Dodaj radnika";
            this.buttonAddEmployee.UseVisualStyleBackColor = true;
            this.buttonAddEmployee.Click += new System.EventHandler(this.buttonAddEmployee_Click);
        
            this.labelNoviRadnikPassword.AutoSize = true;
            this.labelNoviRadnikPassword.Location = new System.Drawing.Point(170, 27);
            this.labelNoviRadnikPassword.Name = "labelNoviRadnikPassword";
            this.labelNoviRadnikPassword.Size = new System.Drawing.Size(47, 13);
            this.labelNoviRadnikPassword.TabIndex = 3;
            this.labelNoviRadnikPassword.Text = "Lozinka:";
        
            this.labelNoviRadnikUsername.AutoSize = true;
            this.labelNoviRadnikUsername.Location = new System.Drawing.Point(17, 27);
            this.labelNoviRadnikUsername.Name = "labelNoviRadnikUsername";
            this.labelNoviRadnikUsername.Size = new System.Drawing.Size(58, 13);
            this.labelNoviRadnikUsername.TabIndex = 2;
            this.labelNoviRadnikUsername.Text = "Username:";
        
            this.textBoxNoviRadnikPassword.Location = new System.Drawing.Point(173, 43);
            this.textBoxNoviRadnikPassword.Name = "textBoxNoviRadnikPassword";
            this.textBoxNoviRadnikPassword.Size = new System.Drawing.Size(138, 20);
            this.textBoxNoviRadnikPassword.TabIndex = 1;
        
            this.textBoxNoviRadnikUsername.Location = new System.Drawing.Point(20, 43);
            this.textBoxNoviRadnikUsername.Name = "textBoxNoviRadnikUsername";
            this.textBoxNoviRadnikUsername.Size = new System.Drawing.Size(138, 20);
            this.textBoxNoviRadnikUsername.TabIndex = 0;
        
            this.groupBoxProjects.Controls.Add(this.labelPreview);
            this.groupBoxProjects.Controls.Add(this.pictureBoxPreview);
            this.groupBoxProjects.Controls.Add(this.buttonOpenFile);
            this.groupBoxProjects.Controls.Add(this.labelFiles);
            this.groupBoxProjects.Controls.Add(this.listBoxFiles);
            this.groupBoxProjects.Controls.Add(this.labelInfo);
            this.groupBoxProjects.Controls.Add(this.textBoxProjectInfo);
            this.groupBoxProjects.Controls.Add(this.listBoxProjects);
            this.groupBoxProjects.Location = new System.Drawing.Point(350, 12);
            this.groupBoxProjects.Name = "groupBoxProjects";
            this.groupBoxProjects.Size = new System.Drawing.Size(738, 552);
            this.groupBoxProjects.TabIndex = 2;
            this.groupBoxProjects.TabStop = false;
            this.groupBoxProjects.Text = "Pregled projekata";
     
            this.labelPreview.AutoSize = true;
            this.labelPreview.Location = new System.Drawing.Point(469, 295);
            this.labelPreview.Name = "labelPreview";
            this.labelPreview.Size = new System.Drawing.Size(76, 13);
            this.labelPreview.TabIndex = 7;
            this.labelPreview.Text = "Preview slike:";
    
            this.pictureBoxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPreview.Location = new System.Drawing.Point(472, 311);
            this.pictureBoxPreview.Name = "pictureBoxPreview";
            this.pictureBoxPreview.Size = new System.Drawing.Size(246, 216);
            this.pictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPreview.TabIndex = 6;
            this.pictureBoxPreview.TabStop = false;
        
            this.buttonOpenFile.Location = new System.Drawing.Point(472, 257);
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Size = new System.Drawing.Size(246, 28);
            this.buttonOpenFile.TabIndex = 5;
            this.buttonOpenFile.Text = "Otvori odabranu datoteku";
            this.buttonOpenFile.UseVisualStyleBackColor = true;
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);
       
            this.labelFiles.AutoSize = true;
            this.labelFiles.Location = new System.Drawing.Point(469, 24);
            this.labelFiles.Name = "labelFiles";
            this.labelFiles.Size = new System.Drawing.Size(52, 13);
            this.labelFiles.TabIndex = 4;
            this.labelFiles.Text = "Datoteke:";
  
            this.listBoxFiles.FormattingEnabled = true;
            this.listBoxFiles.Location = new System.Drawing.Point(472, 40);
            this.listBoxFiles.Name = "listBoxFiles";
            this.listBoxFiles.Size = new System.Drawing.Size(246, 212);
            this.listBoxFiles.TabIndex = 3;
            this.listBoxFiles.SelectedIndexChanged += new System.EventHandler(this.listBoxFiles_SelectedIndexChanged);
  
            this.labelInfo.AutoSize = true;
            this.labelInfo.Location = new System.Drawing.Point(212, 24);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(78, 13);
            this.labelInfo.TabIndex = 2;
            this.labelInfo.Text = "Detalji projekta:";
     
            this.textBoxProjectInfo.Location = new System.Drawing.Point(215, 40);
            this.textBoxProjectInfo.Multiline = true;
            this.textBoxProjectInfo.Name = "textBoxProjectInfo";
            this.textBoxProjectInfo.ReadOnly = true;
            this.textBoxProjectInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxProjectInfo.Size = new System.Drawing.Size(241, 487);
            this.textBoxProjectInfo.TabIndex = 1;
       
            this.listBoxProjects.FormattingEnabled = true;
            this.listBoxProjects.Location = new System.Drawing.Point(18, 24);
            this.listBoxProjects.Name = "listBoxProjects";
            this.listBoxProjects.Size = new System.Drawing.Size(181, 498);
            this.listBoxProjects.TabIndex = 0;
            this.listBoxProjects.SelectedIndexChanged += new System.EventHandler(this.listBoxProjects_SelectedIndexChanged);
       
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 576);
            this.Controls.Add(this.groupBoxProjects);
            this.Controls.Add(this.groupBoxEmployees);
            this.Controls.Add(this.groupBoxCreate);
            this.Name = "sefforma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Šef - upravljanje projektima i radnicima";
            this.groupBoxCreate.ResumeLayout(false);
            this.groupBoxCreate.PerformLayout();
            this.groupBoxEmployees.ResumeLayout(false);
            this.groupBoxEmployees.PerformLayout();
            this.groupBoxProjects.ResumeLayout(false);
            this.groupBoxProjects.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).EndInit();
            this.ResumeLayout(false);
        }
    }
}