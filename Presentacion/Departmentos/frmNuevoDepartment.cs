using Mecanica.Datos;
using Mecanica.Datos.Entidades;
using Mecanica.Negocio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Mecanica.Presentacion.Departmentos
{
    public partial class frmNuevoDepartment : Form
    {
        short _id = 0;
        public readonly DepartmentServices _departmentServices = new DepartmentServices();
        public readonly mecanicaDbContext _mecanicaDbContext = new mecanicaDbContext();

        public frmNuevoDepartment()
        {
            InitializeComponent();
        }
        public frmNuevoDepartment(short id)
        {
            InitializeComponent();
            _id = id;
        }
        private void frmNuevoDepartment_Load(object sender, EventArgs e)
        {
            cargarLista();
        }

        public void cargarLista()
        {
            lstDepartamentos.DataSource = null;

            lstDepartamentos.DataSource = _departmentServices.todos();

            lstDepartamentos.ValueMember = "DepartmentID";
            lstDepartamentos.DisplayMember = "name";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var departamento = new Department
            {
                Name = txtName.Text.Trim(),
                GroupName = txtGroupName.Text.Trim()
            };

            try
            {
                if (_departmentServices.insertar(departamento))
                {
                    MessageBox.Show("Se guardo con exitoso");
                    cargarLista();

                    txtName.Clear();
                    txtGroupName.Clear();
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
            if (lstDepartamentos.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un departamento");
                return;
            }

            if (txtName.Text.Trim() == "" || txtGroupName.Text.Trim() == "")
            {
                MessageBox.Show("Complete todos los cuadros para actualizar");
                return;
            }

            try
            {
                var departamento = new Department
                {
                    DepartmentID = _id,
                    Name = txtName.Text.Trim(),
                    GroupName = txtGroupName.Text.Trim()
                };

                if (_departmentServices.actualizar(departamento))
                {
                    MessageBox.Show("Se actualizo con exito");

                    cargarLista();

                    txtName.Clear();
                    txtGroupName.Clear();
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

        private void lstDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDepartamentos.SelectedItem is Department departamento)
            {
                _id = departamento.DepartmentID;

                txtName.Text = departamento.Name;
                txtGroupName.Text = departamento.GroupName;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstDepartamentos.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un departamento que desee eliminar");
                return;
            }

            DialogResult mensaje = MessageBox.Show(
                "Desea eliminar este departamento", "Confirmar eliminacion", MessageBoxButtons.YesNo
                );

            try
            {
                if (mensaje == DialogResult.Yes)
                {
                    if (_departmentServices.eliminar((short)lstDepartamentos.SelectedValue))
                    {
                        MessageBox.Show("Departamento", "Se elemino con exito",
                            MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        cargarLista();

                        txtName.Clear();
                        txtGroupName.Clear();
                        _id = 0;
                    }
                    else
                    {
                        MessageBox.Show("Departamento", "No se elemino el departamento",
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
            txtGroupName.Clear();
        }
    }
}
