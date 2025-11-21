using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Evaluacion_4
{
    public partial class RegistroTareaForm : Form
    {

        public PanelForm panel;
        public RegistroTareaForm(PanelForm panel)
        {
            InitializeComponent();
            this.panel = panel;
            textBoxTitulo.Focus();
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            string titulo = this.textBoxTitulo.Text;
            string descripcion = this.textBoxDescripcion.Text;

            if (titulo == "" || descripcion == "")
            {
                // Metodo para mostrar una pequeña ventana que indica se debe escribir un titulo y una descripcion.
                MessageBox.Show("Debe escribir un titulo y descripcion para la terea.", "Listo!", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else 
            {
                // Funcion que envia el texto al textBox del panel de administrador.
                panel.AgregarTarea(titulo, descripcion);
                // Metodo para mostrar una pequeña ventana que indica que la tarea se ha registrado correcatmente.
                MessageBox.Show("Tarea registrada.", "Listo!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Metodo para cerrar la ventana.
                this.Close();

            }
                
        }

        private void RegistroTareaForm_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
        // Funcion para cerrar la ventana donde se escriben las tareas a agregar.
        private void buttonSalirNota_Click(object sender, EventArgs e)
        {
            // Metodo para cerrar la ventana.
            this.Close();
        }
    }
}
