namespace WindowsFormsApp1
{
    partial class Resumen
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
            this.label1 = new System.Windows.Forms.Label();
            this.totalRecaudadoTextBox = new System.Windows.Forms.TextBox();
            this.totalRecaudadoPorCategoriaDataGridView = new System.Windows.Forms.DataGridView();
            this.categoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.importe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.filtroFecha = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.filtroHoraDesdeTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.filtroHoraHastaTextBox = new System.Windows.Forms.TextBox();
            this.cantidadVehiculosTextBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buscarCantidadVehiculosBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.totalRecaudadoPorCategoriaDataGridView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Total Recaudado";
            // 
            // totalRecaudadoTextBox
            // 
            this.totalRecaudadoTextBox.Enabled = false;
            this.totalRecaudadoTextBox.Location = new System.Drawing.Point(108, 6);
            this.totalRecaudadoTextBox.Name = "totalRecaudadoTextBox";
            this.totalRecaudadoTextBox.Size = new System.Drawing.Size(158, 20);
            this.totalRecaudadoTextBox.TabIndex = 1;
            // 
            // totalRecaudadoPorCategoriaDataGridView
            // 
            this.totalRecaudadoPorCategoriaDataGridView.AllowUserToAddRows = false;
            this.totalRecaudadoPorCategoriaDataGridView.AllowUserToDeleteRows = false;
            this.totalRecaudadoPorCategoriaDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.totalRecaudadoPorCategoriaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.totalRecaudadoPorCategoriaDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.categoria,
            this.importe});
            this.totalRecaudadoPorCategoriaDataGridView.Location = new System.Drawing.Point(15, 47);
            this.totalRecaudadoPorCategoriaDataGridView.Name = "totalRecaudadoPorCategoriaDataGridView";
            this.totalRecaudadoPorCategoriaDataGridView.Size = new System.Drawing.Size(251, 150);
            this.totalRecaudadoPorCategoriaDataGridView.TabIndex = 2;
            // 
            // categoria
            // 
            this.categoria.DataPropertyName = "categoria";
            this.categoria.HeaderText = "Categoría";
            this.categoria.Name = "categoria";
            this.categoria.ReadOnly = true;
            // 
            // importe
            // 
            this.importe.DataPropertyName = "importe";
            this.importe.HeaderText = "Importe";
            this.importe.Name = "importe";
            this.importe.ReadOnly = true;
            // 
            // filtroFecha
            // 
            this.filtroFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.filtroFecha.Location = new System.Drawing.Point(134, 29);
            this.filtroFecha.Name = "filtroFecha";
            this.filtroFecha.Size = new System.Drawing.Size(102, 20);
            this.filtroFecha.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(85, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Fecha";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(60, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Hora desde";
            // 
            // filtroHoraDesdeTextBox
            // 
            this.filtroHoraDesdeTextBox.Location = new System.Drawing.Point(134, 57);
            this.filtroHoraDesdeTextBox.Name = "filtroHoraDesdeTextBox";
            this.filtroHoraDesdeTextBox.Size = new System.Drawing.Size(100, 20);
            this.filtroHoraDesdeTextBox.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(63, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Hora hasta";
            // 
            // filtroHoraHastaTextBox
            // 
            this.filtroHoraHastaTextBox.Location = new System.Drawing.Point(134, 85);
            this.filtroHoraHastaTextBox.Name = "filtroHoraHastaTextBox";
            this.filtroHoraHastaTextBox.Size = new System.Drawing.Size(100, 20);
            this.filtroHoraHastaTextBox.TabIndex = 8;
            // 
            // cantidadVehiculosTextBox
            // 
            this.cantidadVehiculosTextBox.Enabled = false;
            this.cantidadVehiculosTextBox.Location = new System.Drawing.Point(134, 163);
            this.cantidadVehiculosTextBox.Name = "cantidadVehiculosTextBox";
            this.cantidadVehiculosTextBox.Size = new System.Drawing.Size(102, 20);
            this.cantidadVehiculosTextBox.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 166);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Cantidad de vehículos";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.buscarCantidadVehiculosBtn);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cantidadVehiculosTextBox);
            this.groupBox1.Controls.Add(this.filtroHoraHastaTextBox);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.filtroHoraDesdeTextBox);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.filtroFecha);
            this.groupBox1.Location = new System.Drawing.Point(14, 216);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(252, 233);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cantidad de vehículos";
            // 
            // buscarCantidadVehiculosBtn
            // 
            this.buscarCantidadVehiculosBtn.Location = new System.Drawing.Point(11, 120);
            this.buscarCantidadVehiculosBtn.Name = "buscarCantidadVehiculosBtn";
            this.buscarCantidadVehiculosBtn.Size = new System.Drawing.Size(223, 25);
            this.buscarCantidadVehiculosBtn.TabIndex = 11;
            this.buscarCantidadVehiculosBtn.Text = "Buscar";
            this.buscarCantidadVehiculosBtn.UseVisualStyleBackColor = true;
            this.buscarCantidadVehiculosBtn.Click += new System.EventHandler(this.buscarCantidadVehiculosBtn_Click);
            // 
            // Resumen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(274, 461);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.totalRecaudadoPorCategoriaDataGridView);
            this.Controls.Add(this.totalRecaudadoTextBox);
            this.Controls.Add(this.label1);
            this.Name = "Resumen";
            this.Text = "Resumen";
            this.Load += new System.EventHandler(this.Resumen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.totalRecaudadoPorCategoriaDataGridView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox totalRecaudadoTextBox;
        private System.Windows.Forms.DataGridView totalRecaudadoPorCategoriaDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn importe;
        private System.Windows.Forms.DateTimePicker filtroFecha;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox filtroHoraDesdeTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox filtroHoraHastaTextBox;
        private System.Windows.Forms.TextBox cantidadVehiculosTextBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buscarCantidadVehiculosBtn;
    }
}