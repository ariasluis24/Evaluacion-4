namespace Evaluacion_4
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonAceptar_Click(object sender, EventArgs e)
        {
            // Declaracion de variables para obtener el texto de los campos de texto.
            string usuario = userBox.Text;
            string clave = passwordBox.Text;

            // Condicion para veirficar usuario y clave
            if (usuario == "admin" && clave == "1234")
            {
                // Creacion de la instancia del panel de administrador.
                PanelForm panel = new PanelForm();
                // Metodo para mostrar la ventana recien creada del panel de administrador.
                panel.Show();

                // Metodo para ocultar la ventana actual.
                this.Hide();
            }

            // Condicion para verificar si alguno de los campos de texto estan vacios.
            else if(usuario == "" || clave == "")
            {
                MessageBox.Show("Por favor, complete ambos campos correctamente.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Condicion para cuando el usuario o la contraseña esten erroneos.
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        //Funcion para cerrar la ventana del programa si el usuario le da click al boton cerrar.
        private void buttonCerrar_Click(object sender, EventArgs e)
        {
            // Metodo para cerrar la ventana actual.
            this.Close();
        }
    }
}
