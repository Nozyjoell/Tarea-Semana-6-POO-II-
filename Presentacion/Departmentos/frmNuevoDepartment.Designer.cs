namespace Mecanica.Presentacion.Departmentos
{
    partial class frmNuevoDepartment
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
            label1 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            txtGroupName = new TextBox();
            label3 = new Label();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            lstDepartamentos = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(185, 29);
            label1.Name = "label1";
            label1.Size = new Size(297, 32);
            label1.TabIndex = 0;
            label1.Text = "Gestion de departamentos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 96);
            label2.Name = "label2";
            label2.Size = new Size(102, 32);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // txtName
            // 
            txtName.Location = new Point(46, 131);
            txtName.Name = "txtName";
            txtName.Size = new Size(205, 39);
            txtName.TabIndex = 2;
            // 
            // txtGroupName
            // 
            txtGroupName.Location = new Point(46, 216);
            txtGroupName.Name = "txtGroupName";
            txtGroupName.Size = new Size(205, 39);
            txtGroupName.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 181);
            label3.Name = "label3";
            label3.Size = new Size(80, 32);
            label3.TabIndex = 3;
            label3.Text = "Grupo";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(46, 289);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(205, 40);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(46, 345);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(205, 40);
            btnEditar.TabIndex = 7;
            btnEditar.Text = "Actualizar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(46, 391);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(205, 40);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(46, 437);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(205, 40);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lstDepartamentos
            // 
            lstDepartamentos.FormattingEnabled = true;
            lstDepartamentos.Location = new Point(277, 96);
            lstDepartamentos.Name = "lstDepartamentos";
            lstDepartamentos.Size = new Size(368, 283);
            lstDepartamentos.TabIndex = 10;
            lstDepartamentos.SelectedIndexChanged += lstDepartamentos_SelectedIndexChanged;
            // 
            // frmNuevoDepartment
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 511);
            Controls.Add(lstDepartamentos);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtGroupName);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "frmNuevoDepartment";
            Text = "frmNuevoDepartment";
            Load += frmNuevoDepartment_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtName;
        private TextBox txtGroupName;
        private Label label3;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnCancelar;
        private ListBox lstDepartamentos;
    }
}