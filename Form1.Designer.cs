namespace Mecanica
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
            btnDepartamentos = new Button();
            btnVentas = new Button();
            SuspendLayout();
            // 
            // btnDepartamentos
            // 
            btnDepartamentos.Location = new Point(135, 93);
            btnDepartamentos.Name = "btnDepartamentos";
            btnDepartamentos.Size = new Size(194, 55);
            btnDepartamentos.TabIndex = 0;
            btnDepartamentos.Text = "Departamentos";
            btnDepartamentos.UseVisualStyleBackColor = true;
            btnDepartamentos.Click += btnDepartamentos_Click;
            // 
            // btnVentas
            // 
            btnVentas.Location = new Point(135, 184);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(194, 52);
            btnVentas.TabIndex = 1;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 368);
            Controls.Add(btnVentas);
            Controls.Add(btnDepartamentos);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnDepartamentos;
        private Button btnVentas;
    }
}
