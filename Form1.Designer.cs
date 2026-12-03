namespace toli_bichig
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblSearch = new Label();
            lblLang = new Label();
            txtSearch = new TextBox();
            cmbLang = new ComboBox();
            lblWords = new Label();
            dgvWords = new DataGridView();
            colNo = new DataGridViewTextBoxColumn();
            colEn = new DataGridViewTextBoxColumn();
            colMn = new DataGridViewTextBoxColumn();
            colRu = new DataGridViewTextBoxColumn();
            lblSaved = new Label();
            lbl1 = new Label();
            dgvSaved = new DataGridView();
            colSaved = new DataGridViewTextBoxColumn();
            lblEn = new Label();
            lblMn = new Label();
            lblRu = new Label();
            txtEn = new TextBox();
            txtMn = new TextBox();
            txtRu = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSave = new Button();
            lblStatus = new ToolStripStatusLabel();
            statusStrip1 = new StatusStrip();
            btnAbout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvWords).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaved).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(0, 28);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(39, 17);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Хайх:";
            // 
            // lblLang
            // 
            lblLang.AutoSize = true;
            lblLang.Location = new Point(456, 28);
            lblLang.Name = "lblLang";
            lblLang.Size = new Size(32, 17);
            lblLang.TabIndex = 3;
            lblLang.Text = "Хэл:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(45, 28);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(405, 25);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbLang
            // 
            cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLang.FormattingEnabled = true;
            cmbLang.Items.AddRange(new object[] { "Англи", "Монгол", "Орос" });
            cmbLang.Location = new Point(494, 28);
            cmbLang.Name = "cmbLang";
            cmbLang.Size = new Size(121, 25);
            cmbLang.TabIndex = 5;
            // 
            // lblWords
            // 
            lblWords.AutoSize = true;
            lblWords.Location = new Point(0, 56);
            lblWords.Name = "lblWords";
            lblWords.Size = new Size(92, 17);
            lblWords.TabIndex = 6;
            lblWords.Text = "toli.db · words";
            // 
            // dgvWords
            // 
            dgvWords.AllowUserToAddRows = false;
            dgvWords.BackgroundColor = Color.White;
            dgvWords.BorderStyle = BorderStyle.None;
            dgvWords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWords.Columns.AddRange(new DataGridViewColumn[] { colNo, colEn, colMn, colRu });
            dgvWords.Location = new Point(0, 76);
            dgvWords.MultiSelect = false;
            dgvWords.Name = "dgvWords";
            dgvWords.ReadOnly = true;
            dgvWords.RowHeadersVisible = false;
            dgvWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWords.Size = new Size(410, 200);
            dgvWords.TabIndex = 7;
            // 
            // colNo
            // 
            colNo.HeaderText = "№";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            colNo.Width = 30;
            // 
            // colEn
            // 
            colEn.HeaderText = "Англи";
            colEn.Name = "colEn";
            colEn.ReadOnly = true;
            // 
            // colMn
            // 
            colMn.HeaderText = "Монгол";
            colMn.Name = "colMn";
            colMn.ReadOnly = true;
            // 
            // colRu
            // 
            colRu.HeaderText = "Орос";
            colRu.Name = "colRu";
            colRu.ReadOnly = true;
            // 
            // lblSaved
            // 
            lblSaved.AutoSize = true;
            lblSaved.Location = new Point(364, 56);
            lblSaved.Name = "lblSaved";
            lblSaved.Size = new Size(147, 17);
            lblSaved.TabIndex = 8;
            lblSaved.Text = "saved.db · saved_words";
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.BackColor = Color.White;
            lbl1.ForeColor = Color.Gray;
            lbl1.Location = new Point(426, 103);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(53, 17);
            lbl1.TabIndex = 10;
            lbl1.Text = "Хоосон";
            // 
            // dgvSaved
            // 
            dgvSaved.AllowUserToAddRows = false;
            dgvSaved.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvSaved.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSaved.BackgroundColor = Color.White;
            dgvSaved.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(198, 239, 173);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.DarkSeaGreen;
            dataGridViewCellStyle1.SelectionBackColor = Color.LightGreen;
            dataGridViewCellStyle1.SelectionForeColor = Color.LightGreen;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSaved.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSaved.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSaved.Columns.AddRange(new DataGridViewColumn[] { colSaved });
            dgvSaved.EnableHeadersVisualStyles = false;
            dgvSaved.Location = new Point(416, 76);
            dgvSaved.MultiSelect = false;
            dgvSaved.Name = "dgvSaved";
            dgvSaved.ReadOnly = true;
            dgvSaved.RowHeadersVisible = false;
            dgvSaved.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSaved.Size = new Size(199, 123);
            dgvSaved.TabIndex = 9;
            // 
            // colSaved
            // 
            colSaved.HeaderText = "Санасан үгс";
            colSaved.Name = "colSaved";
            colSaved.ReadOnly = true;
            // 
            // lblEn
            // 
            lblEn.AutoSize = true;
            lblEn.Location = new Point(0, 294);
            lblEn.Name = "lblEn";
            lblEn.Size = new Size(42, 17);
            lblEn.TabIndex = 11;
            lblEn.Text = "Англи";
            // 
            // lblMn
            // 
            lblMn.AutoSize = true;
            lblMn.Location = new Point(171, 294);
            lblMn.Name = "lblMn";
            lblMn.Size = new Size(55, 17);
            lblMn.TabIndex = 12;
            lblMn.Text = "Монгол";
            // 
            // lblRu
            // 
            lblRu.AutoSize = true;
            lblRu.Location = new Point(364, 294);
            lblRu.Name = "lblRu";
            lblRu.Size = new Size(40, 17);
            lblRu.TabIndex = 13;
            lblRu.Text = "Орос";
            // 
            // txtEn
            // 
            txtEn.Location = new Point(45, 291);
            txtEn.Name = "txtEn";
            txtEn.Size = new Size(100, 25);
            txtEn.TabIndex = 14;
            // 
            // txtMn
            // 
            txtMn.Location = new Point(232, 291);
            txtMn.Name = "txtMn";
            txtMn.Size = new Size(100, 25);
            txtMn.TabIndex = 15;
            // 
            // txtRu
            // 
            txtRu.Location = new Point(411, 291);
            txtRu.Name = "txtRu";
            txtRu.Size = new Size(100, 25);
            txtRu.TabIndex = 16;
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(0, 341);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 34);
            btnAdd.TabIndex = 17;
            btnAdd.Text = "+ Нэмэх";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Location = new Point(106, 341);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 34);
            btnEdit.TabIndex = 18;
            btnEdit.Text = "Засах";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(218, 341);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 34);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "Устгах";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(329, 341);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 34);
            btnClear.TabIndex = 20;
            btnClear.Text = "Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.SeaGreen;
            btnSave.Location = new Point(436, 341);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 34);
            btnSave.TabIndex = 21;
            btnSave.Text = "Санах";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(134, 17);
            lblStatus.Text = "Нийт: 10 үг · Санасан: 0";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new Point(0, 388);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(632, 22);
            statusStrip1.TabIndex = 22;
            statusStrip1.Text = "statusStrip1";
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(540, 316);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(75, 23);
            btnAbout.TabIndex = 23;
            btnAbout.Text = "Тухай";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 410);
            Controls.Add(btnAbout);
            Controls.Add(statusStrip1);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(txtRu);
            Controls.Add(txtMn);
            Controls.Add(txtEn);
            Controls.Add(lblRu);
            Controls.Add(lblMn);
            Controls.Add(lblEn);
            Controls.Add(lbl1);
            Controls.Add(dgvSaved);
            Controls.Add(lblSaved);
            Controls.Add(dgvWords);
            Controls.Add(lblWords);
            Controls.Add(cmbLang);
            Controls.Add(txtSearch);
            Controls.Add(lblLang);
            Controls.Add(lblSearch);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Гурван хэлний толь бичиг";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvWords).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaved).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblSearch;
        private Label lblLang;
        private TextBox txtSearch;
        private ComboBox cmbLang;
        private Label lblWords;
        private DataGridView dgvWords;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colEn;
        private DataGridViewTextBoxColumn colMn;
        private DataGridViewTextBoxColumn colRu;
        private Label lblSaved;
        private Label lbl1;
        private DataGridView dgvSaved;
        private DataGridViewTextBoxColumn colSaved;
        private Label lblEn;
        private Label lblMn;
        private Label lblRu;
        private TextBox txtEn;
        private TextBox txtMn;
        private TextBox txtRu;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSave;
        private ToolStripStatusLabel lblStatus;
        private StatusStrip statusStrip1;
        private Button btnAbout;
    }
}
