namespace PracticaFinal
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
            label1 = new Label();
            cmbDepartamentos = new ComboBox();
            label2 = new Label();
            txtId = new TextBox();
            label3 = new Label();
            txtNombre = new TextBox();
            label4 = new Label();
            txtLocalidad = new TextBox();
            btnInsertarDept = new Button();
            label5 = new Label();
            lstEmpleados = new ListBox();
            label6 = new Label();
            txtApellido = new TextBox();
            label7 = new Label();
            txtOficio = new TextBox();
            label8 = new Label();
            txtSalario = new TextBox();
            btnUpdateEmpleado = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 33);
            label1.Name = "label1";
            label1.Size = new Size(88, 15);
            label1.TabIndex = 0;
            label1.Text = "Departamentos";
            // 
            // cmbDepartamentos
            // 
            cmbDepartamentos.FormattingEnabled = true;
            cmbDepartamentos.Location = new Point(36, 67);
            cmbDepartamentos.Name = "cmbDepartamentos";
            cmbDepartamentos.Size = new Size(142, 23);
            cmbDepartamentos.TabIndex = 1;
            cmbDepartamentos.SelectedIndexChanged += cmbDepartamentos_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 127);
            label2.Name = "label2";
            label2.Size = new Size(17, 15);
            label2.TabIndex = 2;
            label2.Text = "Id";
            // 
            // txtId
            // 
            txtId.Location = new Point(36, 145);
            txtId.Name = "txtId";
            txtId.Size = new Size(142, 23);
            txtId.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 188);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 4;
            label3.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(36, 206);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(142, 23);
            txtNombre.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 249);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 6;
            label4.Text = "Localidad";
            // 
            // txtLocalidad
            // 
            txtLocalidad.Location = new Point(36, 267);
            txtLocalidad.Name = "txtLocalidad";
            txtLocalidad.Size = new Size(142, 23);
            txtLocalidad.TabIndex = 7;
            // 
            // btnInsertarDept
            // 
            btnInsertarDept.Location = new Point(36, 336);
            btnInsertarDept.Name = "btnInsertarDept";
            btnInsertarDept.Size = new Size(142, 41);
            btnInsertarDept.TabIndex = 8;
            btnInsertarDept.Text = "Insertar departamento";
            btnInsertarDept.UseVisualStyleBackColor = true;
            btnInsertarDept.Click += btnInsertarDept_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(265, 33);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 9;
            label5.Text = "Empleados";
            // 
            // lstEmpleados
            // 
            lstEmpleados.FormattingEnabled = true;
            lstEmpleados.Location = new Point(265, 67);
            lstEmpleados.Name = "lstEmpleados";
            lstEmpleados.Size = new Size(204, 304);
            lstEmpleados.TabIndex = 10;
            lstEmpleados.SelectedIndexChanged += lstEmpleados_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(536, 36);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 11;
            label6.Text = "Apellido";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(536, 67);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(134, 23);
            txtApellido.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(536, 104);
            label7.Name = "label7";
            label7.Size = new Size(39, 15);
            label7.TabIndex = 13;
            label7.Text = "Oficio";
            // 
            // txtOficio
            // 
            txtOficio.Location = new Point(536, 127);
            txtOficio.Name = "txtOficio";
            txtOficio.Size = new Size(134, 23);
            txtOficio.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(536, 168);
            label8.Name = "label8";
            label8.Size = new Size(42, 15);
            label8.TabIndex = 15;
            label8.Text = "Salario";
            // 
            // txtSalario
            // 
            txtSalario.Location = new Point(536, 188);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(134, 23);
            txtSalario.TabIndex = 16;
            // 
            // btnUpdateEmpleado
            // 
            btnUpdateEmpleado.Location = new Point(536, 237);
            btnUpdateEmpleado.Name = "btnUpdateEmpleado";
            btnUpdateEmpleado.Size = new Size(134, 38);
            btnUpdateEmpleado.TabIndex = 17;
            btnUpdateEmpleado.Text = "Update";
            btnUpdateEmpleado.UseVisualStyleBackColor = true;
            btnUpdateEmpleado.Click += btnUpdateEmpleado_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(729, 450);
            Controls.Add(btnUpdateEmpleado);
            Controls.Add(txtSalario);
            Controls.Add(label8);
            Controls.Add(txtOficio);
            Controls.Add(label7);
            Controls.Add(txtApellido);
            Controls.Add(label6);
            Controls.Add(lstEmpleados);
            Controls.Add(label5);
            Controls.Add(btnInsertarDept);
            Controls.Add(txtLocalidad);
            Controls.Add(label4);
            Controls.Add(txtNombre);
            Controls.Add(label3);
            Controls.Add(txtId);
            Controls.Add(label2);
            Controls.Add(cmbDepartamentos);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbDepartamentos;
        private Label label2;
        private TextBox txtId;
        private Label label3;
        private TextBox txtNombre;
        private Label label4;
        private TextBox txtLocalidad;
        private Button btnInsertarDept;
        private Label label5;
        private ListBox lstEmpleados;
        private Label label6;
        private TextBox txtApellido;
        private Label label7;
        private TextBox txtOficio;
        private Label label8;
        private TextBox txtSalario;
        private Button btnUpdateEmpleado;
    }
}
