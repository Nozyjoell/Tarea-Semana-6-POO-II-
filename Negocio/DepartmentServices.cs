using Mecanica.Datos;
using Mecanica.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mecanica.Negocio
{
    public class DepartmentServices
    {
        public readonly mecanicaDbContext _mecanicaDbContext = new mecanicaDbContext();

        public List<Department> todos()
        {
            return _mecanicaDbContext.Departments.ToList();
        }

        public Department uno(short id)
        {
            return _mecanicaDbContext.Departments.FirstOrDefault(d => d.DepartmentID == id);
        }

        public bool insertar(Department departamento)
        {
            try
            {
                _mecanicaDbContext.Departments.Add(departamento);
                _mecanicaDbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool actualizar(Department departamento)
        {
            try
            {
                var depaExistente = _mecanicaDbContext.Departments.FirstOrDefault(d => d.DepartmentID == departamento.DepartmentID);
                if (depaExistente == null)
                {
                    return false;
                }
                depaExistente.Name = departamento.Name;
                depaExistente.GroupName = departamento.GroupName;
                _mecanicaDbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool eliminar(short id)
        {
            try
            {
                var depaExistente = _mecanicaDbContext.Departments.FirstOrDefault(d => d.DepartmentID == id);

                if (depaExistente == null)
                {
                    return false;
                }

                _mecanicaDbContext.Departments.Remove(depaExistente);
                _mecanicaDbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
