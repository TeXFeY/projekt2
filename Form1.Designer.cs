namespace projekt1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.Button buttonManager;
        private System.Windows.Forms.Button buttonEmployee;
        private System.Windows.Forms.Panel panel1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.buttonManager = new System.Windows.Forms.Button();
            this.buttonEmployee = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(21, 19);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(377, 35);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Sustav za upravljanje projektima";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.labelWelcome.Location = new System.Drawing.Point(21, 65);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(377, 24);
            this.labelWelcome.TabIndex = 1;
            this.labelWelcome.Text = "Prijavljen korisnik:";
            this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.buttonManager.Location = new System.Drawing.Point(42, 115);
            this.buttonManager.Name = "buttonManager";
            this.buttonManager.Size = new System.Drawing.Size(334, 35);
            this.buttonManager.TabIndex = 2;
            this.buttonManager.Text = "Manager / Šef";
            this.buttonManager.UseVisualStyleBackColor = true;
            this.buttonManager.Click += new System.EventHandler(this.buttonManager_Click);
          
            this.buttonEmployee.Location = new System.Drawing.Point(42, 165);
            this.buttonEmployee.Name = "buttonEmployee";
            this.buttonEmployee.Size = new System.Drawing.Size(334, 35);
            this.buttonEmployee.TabIndex = 3;
            this.buttonEmployee.Text = "Employee / Radnik";
            this.buttonEmployee.UseVisualStyleBackColor = true;
            this.buttonEmployee.Click += new System.EventHandler(this.buttonEmployee_Click);
            
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.labelTitle);
            this.panel1.Controls.Add(this.labelWelcome);
            this.panel1.Controls.Add(this.buttonManager);
            this.panel1.Controls.Add(this.buttonEmployee);
            this.panel1.Location = new System.Drawing.Point(18, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(419, 229);
            this.panel1.TabIndex = 4;
           
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(455, 267);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Glavni izbornik";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}