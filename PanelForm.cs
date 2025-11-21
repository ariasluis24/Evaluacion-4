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
    public partial class PanelForm : Form
    {
        // Variable para llevar conteo de cuantas tareas se han creado.
        int numTarea = 0;
        public PanelForm()
        {
            InitializeComponent();
        }

        private void Panel_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        // Funcion para cerrar el progrma si el usuario le da click al boton cerrar sesion.
        private void buttonExitPanel_Click(object sender, EventArgs e)
        {
            // Metodo para cerrar la ventana acutalmente en pantalla.
            this.Close();
        }

        // Funcion para agregar texto dentro del textbox
        public void AgregarTarea(string titulo, string descripcion)
        {
            // Contador del numero de tareas hechas.
            numTarea++;
            // Metodo para introducir los parametros titulo y descripcion dentro del textbox.
            textBoxTareas.AppendText(numTarea + " " + titulo + "\r\n" + descripcion + "\r\n" + "-------------------------------------------" + "\r\n");
        }

        private void textBoxTareas_TextChanged(object sender, EventArgs e)
        {

        }
        //Funcion para limpiar cuadro donde aparece las tareas.
        private void buttonLimpiar_Click(object sender, EventArgs e)
        {
            // Cambia el texto del textbox a una cadena de texto vacia.
            textBoxTareas.Text = "";
            // Reinicia el contador de tareas hechas. 
            numTarea = 0;
        }

        // Funcion que se ejecuta al dar click en el boton agregar tarea.
        private void buttonAgregarTarea_Click(object sender, EventArgs e)
        {
            // Metodo para ocultar la ventana actual del panel.
            this.Hide();
            // Delcaracion de un nuevo formulario.
            RegistroTareaForm registroTarea = new RegistroTareaForm(this);
            // Inicializacion de la nueva ventana declarada.
            registroTarea.ShowDialog();
            // Metodo para mostrar la ventana recien creada.
            this.Show();
        }
    }
}
