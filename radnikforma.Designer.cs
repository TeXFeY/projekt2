namespace projekt1
{
    partial class radnikforma
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxProjects;
        private System.Windows.Forms.GroupBox groupBoxProjects;
        private System.Windows.Forms.GroupBox groupBoxDetails;
        private System.Windows.Forms.TextBox textBoxOpis;
        private System.Windows.Forms.TextBox textBoxDnevnik;
        private System.Windows.Forms.TextBox textBoxNewNote;
        private System.Windows.Forms.NumericUpDown numericUpDownProgress;
        private System.Windows.Forms.Label labelOpis;
        private System.Windows.Forms.Label labelDnevnik;
        private System.Windows.Forms.Label labelNewNote;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.Button buttonSaveProgress;
        private System.Windows.Forms.Button buttonAddFile;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.ListBox listBoxFiles;
        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.Label labelFiles;
        private System.Windows.Forms.Label labelPreview;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxProjects = new System.Windows.Forms.ListBox();
            this.groupBoxProjects = new System.Windows.Forms.GroupBox();
            this.groupBoxDetails = new System.Windows.Forms.GroupBox();
            this.labelPreview = new System.Windows.Forms.Label();
            this.pictureBoxPreview = new System.Windows.Forms.PictureBox();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.buttonAddFile = new System.Windows.Forms.Button();
            this.listBoxFiles = new System.Windows.Forms.ListBox();
            this.labelFiles = new System.Windows.Forms.Label();
            this.buttonSaveProgress = new System.Windows.Forms.Button();
            this.labelProgress = new System.Windows.Forms.Label();
            this.numericUpDownProgress = new System.Windows.Forms.NumericUpDown();
            this.labelNewNote = new System.Windows.Forms.Label();
            this.textBoxNewNote = new System.Windows.Forms.TextBox();
            this.labelDnevnik = new System.Windows.Forms.Label();
            this.textBoxDnevnik = new System.Windows.Forms.TextBox();
            this.labelOpis = new System.Windows.Forms.Label();
            this.textBoxOpis = new System.Windows.Forms.TextBox();
            this.groupBoxProjects.SuspendLayout();
            this.groupBoxDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownProgress)).BeginInit();
            this.SuspendLayout();
           
            this.listBoxProjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxProjects.FormattingEnabled = true;
            this.listBoxProjects.Location = new System.Drawing.Point(3, 16);
            this.listBoxProjects.Name = "listBoxProjects";
            this.listBoxProjects.Size = new System.Drawing.Size(243, 533);
            this.listBoxProjects.TabIndex = 0;
            this.listBoxProjects.SelectedIndexChanged += new System.EventHandler(this.listBoxProjects_SelectedIndexChanged);
       
            this.groupBoxProjects.Controls.Add(this.listBoxProjects);
            this.groupBoxProjects.Location = new System.Drawing.Point(12, 12);
            this.groupBoxProjects.Name = "groupBoxProjects";
            this.groupBoxProjects.Size = new System.Drawing.Size(249, 552);
            this.groupBoxProjects.TabIndex = 0;
            this.groupBoxProjects.TabStop = false;
            this.groupBoxProjects.Text = "Moji projekti";
      
            this.groupBoxDetails.Controls.Add(this.labelPreview);
            this.groupBoxDetails.Controls.Add(this.pictureBoxPreview);
            this.groupBoxDetails.Controls.Add(this.buttonOpenFile);
            this.groupBoxDetails.Controls.Add(this.buttonAddFile);
            this.groupBoxDetails.Controls.Add(this.listBoxFiles);
            this.groupBoxDetails.Controls.Add(this.labelFiles);
            this.groupBoxDetails.Controls.Add(this.buttonSaveProgress);
            this.groupBoxDetails.Controls.Add(this.labelProgress);
            this.groupBoxDetails.Controls.Add(this.numericUpDownProgress);
            this.groupBoxDetails.Controls.Add(this.labelNewNote);
            this.groupBoxDetails.Controls.Add(this.textBoxNewNote);
            this.groupBoxDetails.Controls.Add(this.labelDnevnik);
            this.groupBoxDetails.Controls.Add(this.textBoxDnevnik);
            this.groupBoxDetails.Controls.Add(this.labelOpis);
            this.groupBoxDetails.Controls.Add(this.textBoxOpis);
            this.groupBoxDetails.Location = new System.Drawing.Point(267, 12);
            this.groupBoxDetails.Name = "groupBoxDetails";
            this.groupBoxDetails.Size = new System.Drawing.Size(821, 552);
            this.groupBoxDetails.TabIndex = 1;
            this.groupBoxDetails.TabStop = false;
            this.groupBoxDetails.Text = "Detalji projekta";
      
            this.labelPreview.AutoSize = true;
            this.labelPreview.Location = new System.Drawing.Point(527, 274);
            this.labelPreview.Name = "labelPreview";
            this.labelPreview.Size = new System.Drawing.Size(76, 13);
            this.labelPreview.TabIndex = 14;
            this.labelPreview.Text = "Preview slike:";
      
            this.pictureBoxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPreview.Location = new System.Drawing.Point(530, 290);
            this.pictureBoxPreview.Name = "pictureBoxPreview";
            this.pictureBoxPreview.Size = new System.Drawing.Size(272, 238);
            this.pictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPreview.TabIndex = 13;
            this.pictureBoxPreview.TabStop = false;
       
            this.buttonOpenFile.Location = new System.Drawing.Point(530, 236);
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Size = new System.Drawing.Size(132, 28);
            this.buttonOpenFile.TabIndex = 12;
            this.buttonOpenFile.Text = "Otvori datoteku";
            this.buttonOpenFile.UseVisualStyleBackColor = true;
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);
      
            this.buttonAddFile.Location = new System.Drawing.Point(670, 236);
            this.buttonAddFile.Name = "buttonAddFile";
            this.buttonAddFile.Size = new System.Drawing.Size(132, 28);
            this.buttonAddFile.TabIndex = 11;
            this.buttonAddFile.Text = "Dodaj datoteku";
            this.buttonAddFile.UseVisualStyleBackColor = true;
            this.buttonAddFile.Click += new System.EventHandler(this.buttonAddFile_Click);
      
            this.listBoxFiles.FormattingEnabled = true;
            this.listBoxFiles.Location = new System.Drawing.Point(530, 43);
            this.listBoxFiles.Name = "listBoxFiles";
            this.listBoxFiles.Size = new System.Drawing.Size(272, 186);
            this.listBoxFiles.TabIndex = 10;
            this.listBoxFiles.SelectedIndexChanged += new System.EventHandler(this.listBoxFiles_SelectedIndexChanged);
     
            this.labelFiles.AutoSize = true;
            this.labelFiles.Location = new System.Drawing.Point(527, 27);
            this.labelFiles.Name = "labelFiles";
            this.labelFiles.Size = new System.Drawing.Size(91, 13);
            this.labelFiles.TabIndex = 9;
            this.labelFiles.Text = "Priložene datoteke";
         
            this.buttonSaveProgress.Location = new System.Drawing.Point(18, 500);
            this.buttonSaveProgress.Name = "buttonSaveProgress";
            this.buttonSaveProgress.Size = new System.Drawing.Size(493, 28);
            this.buttonSaveProgress.TabIndex = 8;
            this.buttonSaveProgress.Text = "Spremi napredak";
            this.buttonSaveProgress.UseVisualStyleBackColor = true;
            this.buttonSaveProgress.Click += new System.EventHandler(this.buttonSaveProgress_Click);
        
            this.labelProgress.AutoSize = true;
            this.labelProgress.Location = new System.Drawing.Point(15, 356);
            this.labelProgress.Name = "labelProgress";
            this.labelProgress.Size = new System.Drawing.Size(92, 13);
            this.labelProgress.TabIndex = 7;
            this.labelProgress.Text = "Napredak (%):";
        
            this.numericUpDownProgress.Location = new System.Drawing.Point(18, 372);
            this.numericUpDownProgress.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericUpDownProgress.Name = "numericUpDownProgress";
            this.numericUpDownProgress.Size = new System.Drawing.Size(493, 20);
            this.numericUpDownProgress.TabIndex = 6;
        
            this.labelNewNote.AutoSize = true;
            this.labelNewNote.Location = new System.Drawing.Point(15, 405);
            this.labelNewNote.Name = "labelNewNote";
            this.labelNewNote.Size = new System.Drawing.Size(72, 13);
            this.labelNewNote.TabIndex = 5;
            this.labelNewNote.Text = "Nova bilješka:";
        
            this.textBoxNewNote.Location = new System.Drawing.Point(18, 421);
            this.textBoxNewNote.Multiline = true;
            this.textBoxNewNote.Name = "textBoxNewNote";
            this.textBoxNewNote.Size = new System.Drawing.Size(493, 71);
            this.textBoxNewNote.TabIndex = 4;
       
            this.labelDnevnik.AutoSize = true;
            this.labelDnevnik.Location = new System.Drawing.Point(15, 126);
            this.labelDnevnik.Name = "labelDnevnik";
            this.labelDnevnik.Size = new System.Drawing.Size(74, 13);
            this.labelDnevnik.TabIndex = 3;
            this.labelDnevnik.Text = "Dnevnik rada:";
         
            this.textBoxDnevnik.Location = new System.Drawing.Point(18, 142);
            this.textBoxDnevnik.Multiline = true;
            this.textBoxDnevnik.Name = "textBoxDnevnik";
            this.textBoxDnevnik.ReadOnly = true;
            this.textBoxDnevnik.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxDnevnik.Size = new System.Drawing.Size(493, 200);
            this.textBoxDnevnik.TabIndex = 2;
          
            this.labelOpis.AutoSize = true;
            this.labelOpis.Location = new System.Drawing.Point(15, 27);
            this.labelOpis.Name = "labelOpis";
            this.labelOpis.Size = new System.Drawing.Size(71, 13);
            this.labelOpis.TabIndex = 1;
            this.labelOpis.Text = "Opis zadatka:";
         
            this.textBoxOpis.Location = new System.Drawing.Point(18, 43);
            this.textBoxOpis.Multiline = true;
            this.textBoxOpis.Name = "textBoxOpis";
            this.textBoxOpis.ReadOnly = true;
            this.textBoxOpis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOpis.Size = new System.Drawing.Size(493, 70);
            this.textBoxOpis.TabIndex = 0;
          
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 576);
            this.Controls.Add(this.groupBoxDetails);
            this.Controls.Add(this.groupBoxProjects);
            this.Name = "radnikforma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Radnik - projekti i napredak";
            this.groupBoxProjects.ResumeLayout(false);
            this.groupBoxDetails.ResumeLayout(false);
            this.groupBoxDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownProgress)).EndInit();
            this.ResumeLayout(false);
        }
    }
}