using Mecanica.Datos;
using Mecanica.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mecanica.Negocio
{
    public class SalesReasonServices
    {
        public readonly mecanicaDbContext _mecanicaDbContext = new mecanicaDbContext();

        public List<SalesReason> todos()
        {
            return _mecanicaDbContext.SalesReasons.ToList();
        }

        public SalesReason uno(int id)
        {
            return _mecanicaDbContext.SalesReasons.FirstOrDefault(s => s.SalesReasonID == id);
        }

        public bool insertar(SalesReason ventas)
        {
            try
            {
                _mecanicaDbContext.SalesReasons.Add(ventas);
                _mecanicaDbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool actualizar(SalesReason ventas)
        {
            try
            {
                var ventasExistente = _mecanicaDbContext.SalesReasons.FirstOrDefault(s => s.SalesReasonID == ventas.SalesReasonID);
                if (ventasExistente == null)
                {
                    return false;
                }
                ventasExistente.Name = ventas.Name;
                ventasExistente.ReasonType = ventas.ReasonType;
                _mecanicaDbContext.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool eliminar(int id)
        {
            try
            {
                var ventasExistente = _mecanicaDbContext.SalesReasons.FirstOrDefault(s => s.SalesReasonID == id);

                if (ventasExistente == null)
                {
                    return false;
                }

                _mecanicaDbContext.SalesReasons.Remove(ventasExistente);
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
