using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo_Seguridad
{
    public class Cls_Facultades
    {
        public int codigo_empleado { get; set; }
        public string nombre_completo { get; set; }
        public string puesto { get; set; }
        public string departamento { get; set; }
        public bool estado { get; set; }

        public Cls_Facultades() { }

        public Cls_Facultades(
            int codigo_empleado,
            string nombre_completo,
            string puesto,
            string departamento,
            bool estado)
        {
            this.codigo_empleado = codigo_empleado;
            this.nombre_completo = nombre_completo;
            this.puesto = puesto;
            this.departamento = departamento;
            this.estado = estado;
        }

    }
}
