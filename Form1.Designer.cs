namespace lab_6_LU
{
    partial class Form1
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
            this.NUD_rozmir = new System.Windows.Forms.NumericUpDown();
            this.BСreateGrid = new System.Windows.Forms.Button();
            this.BClear = new System.Windows.Forms.Button();
            this.BClose = new System.Windows.Forms.Button();
            this.A_matrix_dgv = new System.Windows.Forms.DataGridView();
            this.B_vector_dgv = new System.Windows.Forms.DataGridView();
            this.X_vector_dgv = new System.Windows.Forms.DataGridView();
            this.C_matrix_dgv = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.method_ComboBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.NUD_rozmir)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.A_matrix_dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.B_vector_dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.X_vector_dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.C_matrix_dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // NUD_rozmir
            // 
            this.NUD_rozmir.Location = new System.Drawing.Point(512, 12);
            this.NUD_rozmir.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.NUD_rozmir.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.NUD_rozmir.Name = "NUD_rozmir";
            this.NUD_rozmir.ReadOnly = true;
            this.NUD_rozmir.Size = new System.Drawing.Size(120, 38);
            this.NUD_rozmir.TabIndex = 0;
            this.NUD_rozmir.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NUD_rozmir.ValueChanged += new System.EventHandler(this.NUD_rozmir_ValueChanged);
            // 
            // BСreateGrid
            // 
            this.BСreateGrid.Location = new System.Drawing.Point(1084, 854);
            this.BСreateGrid.Name = "BСreateGrid";
            this.BСreateGrid.Size = new System.Drawing.Size(208, 94);
            this.BСreateGrid.TabIndex = 1;
            this.BСreateGrid.Text = "Розв\'язати";
            this.BСreateGrid.UseVisualStyleBackColor = true;
            this.BСreateGrid.Click += new System.EventHandler(this.BСreateGrid_Click);
            // 
            // BClear
            // 
            this.BClear.Location = new System.Drawing.Point(1542, 848);
            this.BClear.Name = "BClear";
            this.BClear.Size = new System.Drawing.Size(168, 94);
            this.BClear.TabIndex = 2;
            this.BClear.Text = "Очистити";
            this.BClear.UseVisualStyleBackColor = true;
            this.BClear.Click += new System.EventHandler(this.BClear_Click);
            // 
            // BClose
            // 
            this.BClose.Location = new System.Drawing.Point(1317, 848);
            this.BClose.Name = "BClose";
            this.BClose.Size = new System.Drawing.Size(174, 106);
            this.BClose.TabIndex = 3;
            this.BClose.Text = "Вихід";
            this.BClose.UseVisualStyleBackColor = true;
            this.BClose.Click += new System.EventHandler(this.BClose_Click);
            // 
            // A_matrix_dgv
            // 
            this.A_matrix_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.A_matrix_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.A_matrix_dgv.ColumnHeadersVisible = false;
            this.A_matrix_dgv.Location = new System.Drawing.Point(36, 134);
            this.A_matrix_dgv.Name = "A_matrix_dgv";
            this.A_matrix_dgv.RowHeadersVisible = false;
            this.A_matrix_dgv.RowHeadersWidth = 102;
            this.A_matrix_dgv.RowTemplate.Height = 40;
            this.A_matrix_dgv.Size = new System.Drawing.Size(756, 410);
            this.A_matrix_dgv.TabIndex = 4;
            this.A_matrix_dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.A_matrix_dgv_CellContentClick);
            // 
            // B_vector_dgv
            // 
            this.B_vector_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.B_vector_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.B_vector_dgv.ColumnHeadersVisible = false;
            this.B_vector_dgv.Location = new System.Drawing.Point(1028, 138);
            this.B_vector_dgv.Name = "B_vector_dgv";
            this.B_vector_dgv.RowHeadersVisible = false;
            this.B_vector_dgv.RowHeadersWidth = 102;
            this.B_vector_dgv.RowTemplate.Height = 40;
            this.B_vector_dgv.Size = new System.Drawing.Size(240, 374);
            this.B_vector_dgv.TabIndex = 5;
            this.B_vector_dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // X_vector_dgv
            // 
            this.X_vector_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.X_vector_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.X_vector_dgv.ColumnHeadersVisible = false;
            this.X_vector_dgv.Location = new System.Drawing.Point(1405, 136);
            this.X_vector_dgv.Name = "X_vector_dgv";
            this.X_vector_dgv.RowHeadersVisible = false;
            this.X_vector_dgv.RowHeadersWidth = 102;
            this.X_vector_dgv.RowTemplate.Height = 40;
            this.X_vector_dgv.Size = new System.Drawing.Size(240, 376);
            this.X_vector_dgv.TabIndex = 6;
            this.X_vector_dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.X_vector_dgv_CellContentClick);
            // 
            // C_matrix_dgv
            // 
            this.C_matrix_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.C_matrix_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.C_matrix_dgv.ColumnHeadersVisible = false;
            this.C_matrix_dgv.Location = new System.Drawing.Point(36, 660);
            this.C_matrix_dgv.Name = "C_matrix_dgv";
            this.C_matrix_dgv.RowHeadersVisible = false;
            this.C_matrix_dgv.RowHeadersWidth = 102;
            this.C_matrix_dgv.RowTemplate.Height = 40;
            this.C_matrix_dgv.Size = new System.Drawing.Size(756, 356);
            this.C_matrix_dgv.TabIndex = 7;
            this.C_matrix_dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.C_matrix_dgv_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(411, 32);
            this.label1.TabIndex = 8;
            this.label1.Text = "Матриця А коефіцієнтів СЛАР";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 592);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(514, 32);
            this.label2.TabIndex = 9;
            this.label2.Text = " Матриця С коефіцієнтів L/U розкладу";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1061, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 32);
            this.label3.TabIndex = 10;
            this.label3.Text = "Вектор В";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1491, 89);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 32);
            this.label4.TabIndex = 11;
            this.label4.Text = "Вектор Х";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(272, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(215, 32);
            this.label5.TabIndex = 12;
            this.label5.Text = "Оберіть розмір";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // method_ComboBox
            // 
            this.method_ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.method_ComboBox.FormattingEnabled = true;
            this.method_ComboBox.Location = new System.Drawing.Point(1067, 608);
            this.method_ComboBox.Name = "method_ComboBox";
            this.method_ComboBox.Size = new System.Drawing.Size(273, 39);
            this.method_ComboBox.TabIndex = 13;
            this.method_ComboBox.SelectedIndexChanged += new System.EventHandler(this.method_ComboBox_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(888, 611);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 32);
            this.label6.TabIndex = 14;
            this.label6.Text = "Метод";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1855, 1173);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.method_ComboBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.C_matrix_dgv);
            this.Controls.Add(this.X_vector_dgv);
            this.Controls.Add(this.B_vector_dgv);
            this.Controls.Add(this.A_matrix_dgv);
            this.Controls.Add(this.BClose);
            this.Controls.Add(this.BClear);
            this.Controls.Add(this.BСreateGrid);
            this.Controls.Add(this.NUD_rozmir);
            this.Name = "Form1";
            this.Text = "Taras-LU";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.NUD_rozmir)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.A_matrix_dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.B_vector_dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.X_vector_dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.C_matrix_dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown NUD_rozmir;
        private System.Windows.Forms.Button BСreateGrid;
        private System.Windows.Forms.Button BClear;
        private System.Windows.Forms.Button BClose;
        private System.Windows.Forms.DataGridView A_matrix_dgv;
        private System.Windows.Forms.DataGridView B_vector_dgv;
        private System.Windows.Forms.DataGridView X_vector_dgv;
        private System.Windows.Forms.DataGridView C_matrix_dgv;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox method_ComboBox;
        private System.Windows.Forms.Label label6;
    }
}

