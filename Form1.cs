using Mecanica.Presentacion.Departmentos;

namespace Mecanica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDepartamentos_Click(object sender, EventArgs e)
        {
            var frmDepartamentos = new frmNuevoDepartment();
            this.Hide();
            frmDepartamentos.ShowDialog();
            this.Show();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            var frmTipoVentas = new frmNuevoTipoVentas();
            this.Hide();
            frmTipoVentas.ShowDialog();
            this.Show();

        }
    }
}
