namespace Mecanica.Presentacion.Departmentos
{
    partial class frmNuevoTipoVentas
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
            lstTipoVentas = new ListBox();
            btnCancelar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            txtReasonType = new TextBox();
            label3 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // lstTipoVentas
            // 
            lstTipoVentas.FormattingEnabled = true;
            lstTipoVentas.Location = new Point(264, 87);
            lstTipoVentas.Name = "lstTipoVentas";
            lstTipoVentas.Size = new Size(368, 283);
            lstTipoVentas.TabIndex = 20;
            lstTipoVentas.SelectedIndexChanged += lstTipoVentas_SelectedIndexChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(33, 428);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(205, 40);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(33, 382);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(205, 40);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(33, 336);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(205, 40);
            btnEditar.TabIndex = 17;
            btnEditar.Text = "Actualizar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(33, 280);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(205, 40);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtReasonType
            // 
            txtReasonType.Location = new Point(33, 207);
            txtReasonType.Name = "txtReasonType";
            txtReasonType.Size = new Size(205, 39);
            txtReasonType.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 172);
            label3.Name = "label3";
            label3.Size = new Size(162, 32);
            label3.TabIndex = 14;
            label3.Text = "Tipo de Venta";
            // 
            // txtName
            // 
            txtName.Location = new Point(33, 122);
            txtName.Name = "txtName";
            txtName.Size = new Size(205, 39);
            txtName.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 87);
            label2.Name = "label2";
            label2.Size = new Size(102, 32);
            label2.TabIndex = 12;
            label2.Text = "Nombre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(172, 20);
            label1.Name = "label1";
            label1.Size = new Size(300, 32);
            label1.TabIndex = 11;
            label1.Text = "Gestion Motipos de ventas";
            // 
            // frmNuevoTipoVentas
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 497);
            Controls.Add(lstTipoVentas);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtReasonType);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "frmNuevoTipoVentas";
            Text = "frmNuevoTipoVentas";
            Load += frmNuevoTipoVentas_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstTipoVentas;
        private Button btnCancelar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnGuardar;
        private TextBox txtReasonType;
        private Label label3;
        private TextBox txtName;
        private Label label2;
        private Label label1;
    }
}