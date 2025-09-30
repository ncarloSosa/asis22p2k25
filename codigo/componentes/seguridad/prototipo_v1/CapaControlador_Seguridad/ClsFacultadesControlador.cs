using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaModelo_Seguridad;


namespace CapaControlador_Seguridad
{
    public class ClsFacultadesControlador
    {
        Cls_FacultadesDAO DAO = new Cls_FacultadesDAO();
        public DataTable ObtenerEmpleados()
        {
            return DAO.ObtenerEmpleados();
        }

        public bool InsertarEmpleado(string nombreCompleto, string puesto, string departamento, bool estado)
        {
            return DAO.InsertarEmpleado(nombreCompleto, puesto, departamento, estado);
        }


        public bool ActualizarEmpleado(int codigoEmpleado, string nombreCompleto, string puesto, string departamento, bool estado)
        {
            return DAO.ActualizarEmpleado(codigoEmpleado, nombreCompleto, puesto, departamento, estado);
        }


        public bool EliminarEmpleado(int codigoEmpleado)
        {
            return DAO.EliminarEmpleado(codigoEmpleado);
        }


        public DataRow ConsultarEmpleadoPorId(int codigoEmpleado)
        {
            return DAO.ConsultarEmpleadoPorId(codigoEmpleado);
        }


    }
}
