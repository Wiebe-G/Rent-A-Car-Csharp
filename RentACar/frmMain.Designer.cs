namespace RentACar
{
    partial class frmMain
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
            pnlTabLayoutMainForm = new TableLayoutPanel();
            pnlTabTopBarMain = new TableLayoutPanel();
            btnOpenProfileForm = new Button();
            btnOpenEmployeePanel = new Button();
            btnOpenOpeningHours = new Button();
            pnlCustomer = new Panel();
            pnlTabLayoutMainForm.SuspendLayout();
            pnlTabTopBarMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTabLayoutMainForm
            // 
            pnlTabLayoutMainForm.BackColor = Color.FromArgb(244, 245, 247);
            pnlTabLayoutMainForm.ColumnCount = 1;
            pnlTabLayoutMainForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlTabLayoutMainForm.Controls.Add(pnlTabTopBarMain, 0, 0);
            pnlTabLayoutMainForm.Controls.Add(pnlCustomer, 0, 1);
            pnlTabLayoutMainForm.Dock = DockStyle.Fill;
            pnlTabLayoutMainForm.Location = new Point(0, 0);
            pnlTabLayoutMainForm.Margin = new Padding(0);
            pnlTabLayoutMainForm.Name = "pnlTabLayoutMainForm";
            pnlTabLayoutMainForm.RowCount = 2;
            pnlTabLayoutMainForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            pnlTabLayoutMainForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabLayoutMainForm.Size = new Size(1134, 467);
            pnlTabLayoutMainForm.TabIndex = 0;
            // 
            // pnlTabTopBarMain
            // 
            pnlTabTopBarMain.BackColor = Color.White;
            pnlTabTopBarMain.ColumnCount = 3;
            pnlTabTopBarMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlTabTopBarMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            pnlTabTopBarMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            pnlTabTopBarMain.Controls.Add(btnOpenProfileForm, 2, 0);
            pnlTabTopBarMain.Controls.Add(btnOpenEmployeePanel, 0, 0);
            pnlTabTopBarMain.Controls.Add(btnOpenOpeningHours, 1, 0);
            pnlTabTopBarMain.Dock = DockStyle.Fill;
            pnlTabTopBarMain.Location = new Point(0, 0);
            pnlTabTopBarMain.Margin = new Padding(0);
            pnlTabTopBarMain.Name = "pnlTabTopBarMain";
            pnlTabTopBarMain.Padding = new Padding(12, 10, 12, 10);
            pnlTabTopBarMain.RowCount = 1;
            pnlTabTopBarMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTabTopBarMain.Size = new Size(1134, 64);
            pnlTabTopBarMain.TabIndex = 0;
            // 
            // btnOpenProfileForm
            // 
            btnOpenProfileForm.BackColor = Color.FromArgb(108, 117, 125);
            btnOpenProfileForm.Cursor = Cursors.Hand;
            btnOpenProfileForm.Dock = DockStyle.Fill;
            btnOpenProfileForm.FlatAppearance.BorderSize = 0;
            btnOpenProfileForm.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 139, 147);
            btnOpenProfileForm.FlatStyle = FlatStyle.Flat;
            btnOpenProfileForm.Font = new Font("Segoe UI", 10.5F);
            btnOpenProfileForm.ForeColor = Color.White;
            btnOpenProfileForm.Location = new Point(904, 13);
            btnOpenProfileForm.Name = "btnOpenProfileForm";
            btnOpenProfileForm.Size = new Size(215, 38);
            btnOpenProfileForm.TabIndex = 0;
            btnOpenProfileForm.Text = "Naam van gebruiker";
            btnOpenProfileForm.UseVisualStyleBackColor = false;
            btnOpenProfileForm.Click += btnOpenProfileForm_Click;
            // 
            // btnOpenEmployeePanel
            // 
            btnOpenEmployeePanel.BackColor = Color.FromArgb(0, 120, 212);
            btnOpenEmployeePanel.Cursor = Cursors.Hand;
            btnOpenEmployeePanel.Dock = DockStyle.Fill;
            btnOpenEmployeePanel.FlatAppearance.BorderSize = 0;
            btnOpenEmployeePanel.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 138, 222);
            btnOpenEmployeePanel.FlatStyle = FlatStyle.Flat;
            btnOpenEmployeePanel.Font = new Font("Segoe UI", 10.5F);
            btnOpenEmployeePanel.ForeColor = Color.White;
            btnOpenEmployeePanel.Location = new Point(15, 13);
            btnOpenEmployeePanel.Name = "btnOpenEmployeePanel";
            btnOpenEmployeePanel.Size = new Size(213, 38);
            btnOpenEmployeePanel.TabIndex = 1;
            btnOpenEmployeePanel.Text = "Medewerkers paneel";
            btnOpenEmployeePanel.UseVisualStyleBackColor = false;
            btnOpenEmployeePanel.Click += btnOpenEmployeePanel_Click;
            // 
            // btnOpenOpeningHours
            // 
            btnOpenOpeningHours.Anchor = AnchorStyles.None;
            btnOpenOpeningHours.BackColor = Color.FromArgb(73, 80, 87);
            btnOpenOpeningHours.Cursor = Cursors.Hand;
            btnOpenOpeningHours.FlatAppearance.BorderSize = 0;
            btnOpenOpeningHours.FlatAppearance.MouseOverBackColor = Color.FromArgb(95, 103, 111);
            btnOpenOpeningHours.FlatStyle = FlatStyle.Flat;
            btnOpenOpeningHours.Font = new Font("Segoe UI", 10.5F);
            btnOpenOpeningHours.ForeColor = Color.White;
            btnOpenOpeningHours.Name = "btnOpenOpeningHours";
            btnOpenOpeningHours.Size = new Size(190, 38);
            btnOpenOpeningHours.TabIndex = 2;
            btnOpenOpeningHours.Text = "Openingstijden";
            btnOpenOpeningHours.UseVisualStyleBackColor = false;
            btnOpenOpeningHours.Click += btnOpenOpeningHours_Click;
            // 
            // pnlCustomer
            // 
            pnlCustomer.BackColor = Color.FromArgb(244, 245, 247);
            pnlCustomer.Dock = DockStyle.Fill;
            pnlCustomer.Location = new Point(0, 64);
            pnlCustomer.Margin = new Padding(0);
            pnlCustomer.Name = "pnlCustomer";
            pnlCustomer.Size = new Size(1134, 403);
            pnlCustomer.TabIndex = 1;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1134, 467);
            Controls.Add(pnlTabLayoutMainForm);
            Name = "frmMain";
            Text = "Alle auto's";
            pnlTabLayoutMainForm.ResumeLayout(false);
            pnlTabTopBarMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlTabLayoutMainForm;
        private TableLayoutPanel pnlTabTopBarMain;
        private Button btnOpenProfileForm;
        private Button btnOpenEmployeePanel;
        private Button btnOpenOpeningHours;
        private Panel pnlCustomer;
    }
}