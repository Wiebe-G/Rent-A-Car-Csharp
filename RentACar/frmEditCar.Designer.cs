namespace RentACar
{
    partial class frmEditCar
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
            pnlTabAdminEditCar = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblMerkEdit = new Label();
            lblModelEdit = new Label();
            lblKentekenEdit = new Label();
            lblTypeEdit = new Label();
            lblDagprijsEdit = new Label();
            lblStatusEdit = new Label();
            txtMerkEdit = new TextBox();
            txtModelEdit = new TextBox();
            txtKentekenEdit = new TextBox();
            txtTypeEdit = new TextBox();
            numDagprijsEdit = new NumericUpDown();
            label7 = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            btnSaveChanges = new Button();
            btnCancelEdit = new Button();
            btnDelete = new Button();
            cmbStatusEdit = new ComboBox();
            pnlTabAdminEditCar.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDagprijsEdit).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTabAdminEditCar
            // 
            pnlTabAdminEditCar.BackColor = Color.FromArgb(244, 245, 247);
            pnlTabAdminEditCar.ColumnCount = 2;
            pnlTabAdminEditCar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            pnlTabAdminEditCar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            pnlTabAdminEditCar.Controls.Add(tableLayoutPanel2, 0, 0);
            pnlTabAdminEditCar.Controls.Add(label7, 1, 0);
            pnlTabAdminEditCar.Controls.Add(tableLayoutPanel3, 0, 1);
            pnlTabAdminEditCar.Controls.Add(btnDelete, 1, 1);
            pnlTabAdminEditCar.Dock = DockStyle.Fill;
            pnlTabAdminEditCar.Location = new Point(0, 0);
            pnlTabAdminEditCar.Name = "pnlTabAdminEditCar";
            pnlTabAdminEditCar.Padding = new Padding(16);
            pnlTabAdminEditCar.RowCount = 2;
            pnlTabAdminEditCar.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            pnlTabAdminEditCar.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            pnlTabAdminEditCar.Size = new Size(1153, 526);
            pnlTabAdminEditCar.TabIndex = 2;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.Transparent;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(lblMerkEdit, 0, 0);
            tableLayoutPanel2.Controls.Add(lblModelEdit, 1, 0);
            tableLayoutPanel2.Controls.Add(lblKentekenEdit, 0, 2);
            tableLayoutPanel2.Controls.Add(lblTypeEdit, 1, 2);
            tableLayoutPanel2.Controls.Add(lblDagprijsEdit, 0, 4);
            tableLayoutPanel2.Controls.Add(lblStatusEdit, 1, 4);
            tableLayoutPanel2.Controls.Add(txtMerkEdit, 0, 1);
            tableLayoutPanel2.Controls.Add(txtModelEdit, 1, 1);
            tableLayoutPanel2.Controls.Add(txtKentekenEdit, 0, 3);
            tableLayoutPanel2.Controls.Add(txtTypeEdit, 1, 3);
            tableLayoutPanel2.Controls.Add(numDagprijsEdit, 0, 5);
            tableLayoutPanel2.Controls.Add(cmbStatusEdit, 1, 5);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(19, 19);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 6;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.10101F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 23.23232F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.10101F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 23.2323227F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10.10101F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 23.23232F));
            tableLayoutPanel2.Size = new Size(670, 420);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // lblMerkEdit
            // 
            lblMerkEdit.AutoSize = true;
            lblMerkEdit.BackColor = Color.Transparent;
            lblMerkEdit.Dock = DockStyle.Fill;
            lblMerkEdit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMerkEdit.ForeColor = Color.FromArgb(73, 80, 87);
            lblMerkEdit.Location = new Point(3, 0);
            lblMerkEdit.Name = "lblMerkEdit";
            lblMerkEdit.Size = new Size(329, 42);
            lblMerkEdit.TabIndex = 0;
            lblMerkEdit.Text = "Merk";
            lblMerkEdit.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblModelEdit
            // 
            lblModelEdit.AutoSize = true;
            lblModelEdit.BackColor = Color.Transparent;
            lblModelEdit.Dock = DockStyle.Fill;
            lblModelEdit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblModelEdit.ForeColor = Color.FromArgb(73, 80, 87);
            lblModelEdit.Location = new Point(338, 0);
            lblModelEdit.Name = "lblModelEdit";
            lblModelEdit.Size = new Size(329, 42);
            lblModelEdit.TabIndex = 1;
            lblModelEdit.Text = "Model";
            lblModelEdit.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblKentekenEdit
            // 
            lblKentekenEdit.AutoSize = true;
            lblKentekenEdit.BackColor = Color.Transparent;
            lblKentekenEdit.Dock = DockStyle.Fill;
            lblKentekenEdit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblKentekenEdit.ForeColor = Color.FromArgb(73, 80, 87);
            lblKentekenEdit.Location = new Point(3, 140);
            lblKentekenEdit.Name = "lblKentekenEdit";
            lblKentekenEdit.Size = new Size(329, 42);
            lblKentekenEdit.TabIndex = 2;
            lblKentekenEdit.Text = "Kenteken";
            lblKentekenEdit.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblTypeEdit
            // 
            lblTypeEdit.AutoSize = true;
            lblTypeEdit.BackColor = Color.Transparent;
            lblTypeEdit.Dock = DockStyle.Fill;
            lblTypeEdit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTypeEdit.ForeColor = Color.FromArgb(73, 80, 87);
            lblTypeEdit.Location = new Point(338, 140);
            lblTypeEdit.Name = "lblTypeEdit";
            lblTypeEdit.Size = new Size(329, 42);
            lblTypeEdit.TabIndex = 3;
            lblTypeEdit.Text = "Type";
            lblTypeEdit.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblDagprijsEdit
            // 
            lblDagprijsEdit.AutoSize = true;
            lblDagprijsEdit.BackColor = Color.Transparent;
            lblDagprijsEdit.Dock = DockStyle.Fill;
            lblDagprijsEdit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDagprijsEdit.ForeColor = Color.FromArgb(73, 80, 87);
            lblDagprijsEdit.Location = new Point(3, 280);
            lblDagprijsEdit.Name = "lblDagprijsEdit";
            lblDagprijsEdit.Size = new Size(329, 42);
            lblDagprijsEdit.TabIndex = 4;
            lblDagprijsEdit.Text = "Dagprijs";
            lblDagprijsEdit.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblStatusEdit
            // 
            lblStatusEdit.AutoSize = true;
            lblStatusEdit.BackColor = Color.Transparent;
            lblStatusEdit.Dock = DockStyle.Fill;
            lblStatusEdit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblStatusEdit.ForeColor = Color.FromArgb(73, 80, 87);
            lblStatusEdit.Location = new Point(338, 280);
            lblStatusEdit.Name = "lblStatusEdit";
            lblStatusEdit.Size = new Size(329, 42);
            lblStatusEdit.TabIndex = 5;
            lblStatusEdit.Text = "Status";
            lblStatusEdit.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtMerkEdit
            // 
            txtMerkEdit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMerkEdit.BackColor = Color.White;
            txtMerkEdit.BorderStyle = BorderStyle.FixedSingle;
            txtMerkEdit.Font = new Font("Segoe UI", 11F);
            txtMerkEdit.ForeColor = Color.FromArgb(33, 37, 41);
            txtMerkEdit.Location = new Point(3, 64);
            txtMerkEdit.Name = "txtMerkEdit";
            txtMerkEdit.PlaceholderText = "Vul het merk in (audi, bmw, etc)";
            txtMerkEdit.Size = new Size(329, 31);
            txtMerkEdit.TabIndex = 6;
            // 
            // txtModelEdit
            // 
            txtModelEdit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtModelEdit.BackColor = Color.White;
            txtModelEdit.BorderStyle = BorderStyle.FixedSingle;
            txtModelEdit.Font = new Font("Segoe UI", 11F);
            txtModelEdit.ForeColor = Color.FromArgb(33, 37, 41);
            txtModelEdit.Location = new Point(338, 64);
            txtModelEdit.Name = "txtModelEdit";
            txtModelEdit.PlaceholderText = "Vul het model in";
            txtModelEdit.Size = new Size(329, 31);
            txtModelEdit.TabIndex = 7;
            // 
            // txtKentekenEdit
            // 
            txtKentekenEdit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtKentekenEdit.BackColor = Color.White;
            txtKentekenEdit.BorderStyle = BorderStyle.FixedSingle;
            txtKentekenEdit.Font = new Font("Segoe UI", 11F);
            txtKentekenEdit.ForeColor = Color.FromArgb(33, 37, 41);
            txtKentekenEdit.Location = new Point(3, 204);
            txtKentekenEdit.Name = "txtKentekenEdit";
            txtKentekenEdit.PlaceholderText = "Vul het kenteken in";
            txtKentekenEdit.Size = new Size(329, 31);
            txtKentekenEdit.TabIndex = 8;
            // 
            // txtTypeEdit
            // 
            txtTypeEdit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTypeEdit.BackColor = Color.White;
            txtTypeEdit.BorderStyle = BorderStyle.FixedSingle;
            txtTypeEdit.Font = new Font("Segoe UI", 11F);
            txtTypeEdit.ForeColor = Color.FromArgb(33, 37, 41);
            txtTypeEdit.Location = new Point(338, 204);
            txtTypeEdit.Name = "txtTypeEdit";
            txtTypeEdit.PlaceholderText = "Vul hier het type in (suv, etc)";
            txtTypeEdit.Size = new Size(329, 31);
            txtTypeEdit.TabIndex = 9;
            // 
            // numDagprijsEdit
            // 
            numDagprijsEdit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numDagprijsEdit.BackColor = Color.White;
            numDagprijsEdit.BorderStyle = BorderStyle.FixedSingle;
            numDagprijsEdit.Font = new Font("Segoe UI", 11F);
            numDagprijsEdit.ForeColor = Color.FromArgb(33, 37, 41);
            numDagprijsEdit.Location = new Point(3, 344);
            numDagprijsEdit.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numDagprijsEdit.Name = "numDagprijsEdit";
            numDagprijsEdit.Size = new Size(329, 32);
            numDagprijsEdit.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 10.5F);
            label7.ForeColor = Color.FromArgb(108, 117, 125);
            label7.Location = new Point(695, 19);
            label7.Margin = new Padding(3, 3, 3, 3);
            label7.Name = "label7";
            label7.Size = new Size(439, 420);
            label7.TabIndex = 1;
            label7.Text = "Hier afbeelding input, dat komt wanneer afbeeldingen worden toegevoegd\r\n";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.Transparent;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(btnSaveChanges, 1, 0);
            tableLayoutPanel3.Controls.Add(btnCancelEdit, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(19, 445);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(670, 62);
            tableLayoutPanel3.TabIndex = 2;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.BackColor = Color.FromArgb(25, 135, 84);
            btnSaveChanges.Cursor = Cursors.Hand;
            btnSaveChanges.Dock = DockStyle.Fill;
            btnSaveChanges.FlatAppearance.BorderSize = 0;
            btnSaveChanges.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 152, 100);
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.Font = new Font("Segoe UI", 10.5F);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(338, 8);
            btnSaveChanges.Margin = new Padding(3, 8, 3, 8);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(329, 46);
            btnSaveChanges.TabIndex = 0;
            btnSaveChanges.Text = "Sla wijzigingen op";
            btnSaveChanges.UseVisualStyleBackColor = false;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // btnCancelEdit
            // 
            btnCancelEdit.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelEdit.Cursor = Cursors.Hand;
            btnCancelEdit.Dock = DockStyle.Fill;
            btnCancelEdit.FlatAppearance.BorderSize = 0;
            btnCancelEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 139, 147);
            btnCancelEdit.FlatStyle = FlatStyle.Flat;
            btnCancelEdit.Font = new Font("Segoe UI", 10.5F);
            btnCancelEdit.ForeColor = Color.White;
            btnCancelEdit.Location = new Point(3, 8);
            btnCancelEdit.Margin = new Padding(3, 8, 3, 8);
            btnCancelEdit.Name = "btnCancelEdit";
            btnCancelEdit.Size = new Size(329, 46);
            btnCancelEdit.TabIndex = 1;
            btnCancelEdit.Text = "Annuleer";
            btnCancelEdit.UseVisualStyleBackColor = false;
            btnCancelEdit.Click += btnCancelEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(200, 40, 50);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 70, 80);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.5F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(695, 453);
            btnDelete.Margin = new Padding(3, 11, 3, 11);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(439, 46);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Verwijderen";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // cmbStatusEdit
            // 
            cmbStatusEdit.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbStatusEdit.BackColor = Color.White;
            cmbStatusEdit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusEdit.FlatStyle = FlatStyle.Flat;
            cmbStatusEdit.Font = new Font("Segoe UI", 11F);
            cmbStatusEdit.ForeColor = Color.FromArgb(33, 37, 41);
            cmbStatusEdit.FormattingEnabled = true;
            cmbStatusEdit.Items.AddRange(new object[]
{
    "beschikbaar",
    "verhuurd",
    "onderhoud",
    "buiten gebruik"
});
            cmbStatusEdit.Location = new Point(338, 344);
            cmbStatusEdit.Name = "cmbStatusEdit";
            cmbStatusEdit.Size = new Size(329, 33);
            cmbStatusEdit.TabIndex = 11;
            // 
            // frmEditCar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1153, 526);
            Controls.Add(pnlTabAdminEditCar);
            Name = "frmEditCar";
            Text = "Bewerk auto";
            pnlTabAdminEditCar.ResumeLayout(false);
            pnlTabAdminEditCar.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDagprijsEdit).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel pnlTabAdminEditCar;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblMerkEdit;
        private Label lblModelEdit;
        private Label lblKentekenEdit;
        private Label lblTypeEdit;
        private Label lblDagprijsEdit;
        private Label lblStatusEdit;
        private TextBox txtMerkEdit;
        private TextBox txtModelEdit;
        private TextBox txtKentekenEdit;
        private TextBox txtTypeEdit;
        private NumericUpDown numDagprijsEdit;
        private Label label7;
        private TableLayoutPanel tableLayoutPanel3;
        private Button btnSaveChanges;
        private Button btnCancelEdit;
        private Button btnDelete;
        private ComboBox cmbStatusEdit;
    }
}