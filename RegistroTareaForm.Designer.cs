namespace Evaluacion_4
{
    partial class RegistroTareaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTarea = new Label();
            textBoxTitulo = new TextBox();
            textBoxDescripcion = new TextBox();
            labelDescription = new Label();
            buttonCrearNota = new Button();
            buttonSalirNota = new Button();
            SuspendLayout();
            // 
            // labelTarea
            // 
            labelTarea.AutoSize = true;
            labelTarea.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTarea.Location = new Point(31, 20);
            labelTarea.Name = "labelTarea";
            labelTarea.Size = new Size(158, 30);
            labelTarea.TabIndex = 0;
            labelTarea.Text = "Titulo de Tarea";
            // 
            // textBoxTitulo
            // 
            textBoxTitulo.Location = new Point(31, 53);
            textBoxTitulo.Name = "textBoxTitulo";
            textBoxTitulo.PlaceholderText = "Ingrese titulo de la tarea...";
            textBoxTitulo.Size = new Size(285, 23);
            textBoxTitulo.TabIndex = 1;
            // 
            // textBoxDescripcion
            // 
            textBoxDescripcion.Location = new Point(31, 112);
            textBoxDescripcion.Multiline = true;
            textBoxDescripcion.Name = "textBoxDescripcion";
            textBoxDescripcion.PlaceholderText = "Ingrese descripcion de la tarea...";
            textBoxDescripcion.Size = new Size(285, 196);
            textBoxDescripcion.TabIndex = 3;
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDescription.Location = new Point(31, 79);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(214, 30);
            labelDescription.TabIndex = 2;
            labelDescription.Text = "Descripcion de Tarea";
            labelDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonCrearNota
            // 
            buttonCrearNota.Location = new Point(53, 314);
            buttonCrearNota.Name = "buttonCrearNota";
            buttonCrearNota.Size = new Size(77, 33);
            buttonCrearNota.TabIndex = 4;
            buttonCrearNota.Text = "Crear";
            buttonCrearNota.UseVisualStyleBackColor = true;
            buttonCrearNota.Click += buttonNew_Click;
            // 
            // buttonSalirNota
            // 
            buttonSalirNota.Location = new Point(213, 314);
            buttonSalirNota.Name = "buttonSalirNota";
            buttonSalirNota.Size = new Size(77, 33);
            buttonSalirNota.TabIndex = 5;
            buttonSalirNota.Text = "Salir";
            buttonSalirNota.UseVisualStyleBackColor = true;
            buttonSalirNota.Click += buttonSalirNota_Click;
            // 
            // RegistroTareaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 366);
            Controls.Add(buttonSalirNota);
            Controls.Add(buttonCrearNota);
            Controls.Add(textBoxDescripcion);
            Controls.Add(labelDescription);
            Controls.Add(textBoxTitulo);
            Controls.Add(labelTarea);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "RegistroTareaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Tarea";
            FormClosed += RegistroTareaForm_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTarea;
        private TextBox textBoxTitulo;
        private TextBox textBoxDescripcion;
        private Label labelDescription;
        private Button buttonCrearNota;
        private Button buttonSalirNota;
    }
}