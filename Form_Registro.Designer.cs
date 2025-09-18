namespace Multi_soluciones
{
    partial class Form_Registro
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
            dataGridView1 = new DataGridView();
            Column1_name = new DataGridViewTextBoxColumn();
            Column2_last_name = new DataGridViewTextBoxColumn();
            Column3_fecha = new DataGridViewTextBoxColumn();
            Column4_Direccion = new DataGridViewTextBoxColumn();
            Column5_Contacto = new DataGridViewTextBoxColumn();
            Column6_origen = new DataGridViewTextBoxColumn();
            Column7_Observacion = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1_name, Column2_last_name, Column3_fecha, Column4_Direccion, Column5_Contacto, Column6_origen, Column7_Observacion });
            dataGridView1.Location = new Point(28, 51);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(742, 221);
            dataGridView1.TabIndex = 0;
            // 
            // Column1_name
            // 
            Column1_name.HeaderText = "Nombre";
            Column1_name.Name = "Column1_name";
            // 
            // Column2_last_name
            // 
            Column2_last_name.HeaderText = "Apellido";
            Column2_last_name.Name = "Column2_last_name";
            // 
            // Column3_fecha
            // 
            Column3_fecha.HeaderText = "Fecha de Nacimiento";
            Column3_fecha.Name = "Column3_fecha";
            // 
            // Column4_Direccion
            // 
            Column4_Direccion.HeaderText = "Direccion";
            Column4_Direccion.Name = "Column4_Direccion";
            // 
            // Column5_Contacto
            // 
            Column5_Contacto.HeaderText = "Telefono";
            Column5_Contacto.Name = "Column5_Contacto";
            // 
            // Column6_origen
            // 
            Column6_origen.HeaderText = "Nacionalidad";
            Column6_origen.Name = "Column6_origen";
            // 
            // Column7_Observacion
            // 
            Column7_Observacion.HeaderText = "Observacion";
            Column7_Observacion.Name = "Column7_Observacion";
            // 
            // Form_Registro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Name = "Form_Registro";
            Text = "Form_Registro";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1_name;
        private DataGridViewTextBoxColumn Column2_last_name;
        private DataGridViewTextBoxColumn Column3_fecha;
        private DataGridViewTextBoxColumn Column4_Direccion;
        private DataGridViewTextBoxColumn Column5_Contacto;
        private DataGridViewTextBoxColumn Column6_origen;
        private DataGridViewTextBoxColumn Column7_Observacion;
    }
}