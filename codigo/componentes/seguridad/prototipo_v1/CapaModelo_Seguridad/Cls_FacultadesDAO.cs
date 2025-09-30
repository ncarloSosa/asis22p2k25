using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Odbc;
using System.Data;

namespace CapaModelo_Seguridad
{
    public class Cls_FacultadesDAO
    {
        Conexion conexion = new Conexion();
        public DataTable ObtenerEmpleados()
        {
            DataTable dt = new DataTable();
            string query = "SELECT codigo_facultad, nombre_facultad FROM facultades";

            using (OdbcConnection conn = conexion.conexion())
            {
                using (OdbcCommand cmd = new OdbcCommand(query, conn))
                {
                    using (OdbcDataAdapter da = new OdbcDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
        public bool InsertarEmpleado(string nombreCompleto, string puesto, string departamento, bool estado)
        {
            string query = "INSERT INTO empleados (codigo_facultades, nombre_facultad, estatus_facultad) VALUES (?, ?, ?)";
            using (OdbcConnection conn = conexion.conexion())
            {
                using (OdbcCommand cmd = new OdbcCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", nombreCompleto);
                    cmd.Parameters.AddWithValue("?", puesto);
                    cmd.Parameters.AddWithValue("?", departamento);
                    cmd.Parameters.AddWithValue("?", estado ? 1 : 0);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        public bool ActualizarEmpleado(int codigoEmpleado, string nombreCompleto, string puesto, string departamento, bool estado)
        {
            string query = "UPDATE empleados SET nombre_completo = ?, puesto = ?, departamento = ?, estado = ? WHERE codigo_empleado = ?";
            using (OdbcConnection conn = conexion.conexion())
            {
                using (OdbcCommand cmd = new OdbcCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", nombreCompleto);
                    cmd.Parameters.AddWithValue("?", puesto);
                    cmd.Parameters.AddWithValue("?", departamento);
                    cmd.Parameters.AddWithValue("?", estado ? 1 : 0);
                    cmd.Parameters.AddWithValue("?", codigoEmpleado);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        public bool EliminarEmpleado(int codigoEmpleado)
        {
            string query = "DELETE FROM empleados WHERE codigo_empleado = ?";
            using (OdbcConnection conn = conexion.conexion())
            {
                using (OdbcCommand cmd = new OdbcCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", codigoEmpleado);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        public DataRow ConsultarEmpleadoPorId(int codigoEmpleado)
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM empleados WHERE codigo_empleado = ?";
            using (OdbcConnection conn = conexion.conexion())
            {
                using (OdbcCommand cmd = new OdbcCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("?", codigoEmpleado);
                    using (OdbcDataAdapter da = new OdbcDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;


        }
    }
}
