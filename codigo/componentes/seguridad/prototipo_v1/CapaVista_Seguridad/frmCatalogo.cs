using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaControlador_Seguridad;

namespace CapaVista_Seguridad
{
    public partial class frmCatalogo : Form
    {
        ClsFacultadesControlador controlador = new ClsFacultadesControlador();
        int empleadoActual = -1;
        public frmCatalogo()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            CargarComboEmpleados();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            Txt_nombre.Text = "";
            Txt_puesto.Text = "";
            Txt_departamento.Text = "";
            empleadoActual = -1;
        }

        private void CargarComboEmpleados()
        {
            DataTable facultades = controlador.ObtenerEmpleados();
            Cbo_buscar.DataSource = facultades;
            Cbo_buscar.DisplayMember = "nombre_facultad";
            Cbo_buscar.ValueMember = "estatus_facultad";
            Cbo_buscar.SelectedIndex = -1;
        }

        private void Btn_guardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Txt_nombre.Text) ||
                           string.IsNullOrWhiteSpace(Txt_puesto.Text) ||
                           string.IsNullOrWhiteSpace(Txt_departamento.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool exito = controlador.InsertarEmpleado(
               Txt_nombre.Text,
               Txt_puesto.Text,
               Txt_departamento.Text,
               true 
           );
            if (exito)
            {
                MessageBox.Show("Empleado guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
    
                CargarComboEmpleados();
                LimpiarCampos();

            }
            else
            {
                MessageBox.Show("Error al guardar empleado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

      

        

        private void Btn_salir_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Btn_crear_Click_1(object sender, EventArgs e)
        {
            if (Cbo_buscar.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un empleado para buscar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;


            }

            int codigoEmpleado = Convert.ToInt32(Cbo_buscar.SelectedValue);
            DataRow datos = controlador.ConsultarEmpleadoPorId(codigoEmpleado);

            if (datos != null)
            {
                Txt_nombre.Text = datos["nombre_facultad"].ToString();
                Txt_puesto.Text = datos["codigo_facultad"].ToString();
                Txt_departamento.Text = datos["estatus_facultad"].ToString();
                empleadoActual = codigoEmpleado;
            }
        }
    }
}
