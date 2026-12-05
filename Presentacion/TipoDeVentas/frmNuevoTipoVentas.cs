using Mecanica.Datos.Entidades;
using Mecanica.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Mecanica.Presentacion.Departmentos
{
    public partial class frmNuevoTipoVentas : Form
    {
        int _id = 0;
        public readonly SalesReasonServices _salesReasonService = new SalesReasonServices();

        public frmNuevoTipoVentas()
        {
            InitializeComponent();
        }

        public frmNuevoTipoVentas(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void frmNuevoTipoVentas_Load(object sender, EventArgs e)
        {
            cargarLista();
        }

        public void cargarLista()
        {
            lstTipoVentas.DataSource = null;

            lstTipoVentas.DataSource = _salesReasonService.todos();

            lstTipoVentas.ValueMember = "SalesReasonID";
            lstTipoVentas.DisplayMember = "name";
        }

        private void lstTipoVentas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTipoVentas.SelectedItem is SalesReason ventas)
            {
                _id = ventas.SalesReasonID;

                txtName.Text = ventas.Name;
                txtReasonType.Text = ventas.ReasonType;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var ventas = new SalesReason
            {
                Name = txtName.Text.Trim(),
                ReasonType = txtReasonType.Text.Trim()
            };

            try
            {
                if (_salesReasonService.insertar(ventas))
                {
                    MessageBox.Show("Se guardo con exitoso");
                    cargarLista();

                    txtName.Clear();
                    txtReasonType.Clear();
                }
                else
                {
                    MessageBox.Show("Ocurrio un error al guardar");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrio un error al guardar");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lstTipoVentas.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un departamento");
                return;
            }

            if (txtName.Text.Trim() == "" || txtReasonType.Text.Trim() == "")
            {
                MessageBox.Show("Complete todos los cuadros para actualizar");
                return;
            }

            try
            {
                var ventas = new SalesReason
                {
                    SalesReasonID = _id,
                    Name = txtName.Text.Trim(),
                    ReasonType = txtReasonType.Text.Trim()
                };

                if (_salesReasonService.actualizar(ventas))
                {
                    MessageBox.Show("Se actualizo con exito");

                    cargarLista();

                    txtName.Clear();
                    txtReasonType.Clear();
                    _id = 0;
                }
                else
                {
                    MessageBox.Show("Ocurrio un error al actualizar");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrio un error al actualizar");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstTipoVentas.SelectedItem == null)
            {
                MessageBox.Show("Seleccione el tipo de venta que desee eliminar");
                return;
            }

            DialogResult mensaje = MessageBox.Show(
                "Desea eliminar este tipo de venta", "Confirmar eliminacion", MessageBoxButtons.YesNo
                );

            try
            {
                if (mensaje == DialogResult.Yes)
                {
                    if (_salesReasonService.eliminar((int)lstTipoVentas.SelectedValue))
                    {
                        MessageBox.Show("Tipo de venta", "Se elemino con exito",
                            MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        cargarLista();

                        txtName.Clear();
                        txtReasonType.Clear();
                        _id = 0;
                    }
                    else
                    {
                        MessageBox.Show("Tipo de venta", "No se elemino el tipo",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error al eliminar");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtReasonType.Clear();
        }
    }
}
