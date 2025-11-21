namespace Evaluacion_4
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            userBox = new TextBox();
            passwordBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            buttonAceptar = new Button();
            buttonCerrar = new Button();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // userBox
            // 
            userBox.Location = new Point(70, 116);
            userBox.Name = "userBox";
            userBox.Size = new Size(140, 23);
            userBox.TabIndex = 0;
            // 
            // passwordBox
            // 
            passwordBox.Location = new Point(70, 169);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(140, 23);
            passwordBox.TabIndex = 1;
            passwordBox.UseSystemPasswordChar = true;
            passwordBox.TextChanged += textBox2_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(69, 98);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 2;
            label1.Text = "Usuario:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(69, 151);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 3;
            label2.Text = "Contraseña:";
            label2.Click += label2_Click;
            // 
            // buttonAceptar
            // 
            buttonAceptar.Location = new Point(81, 198);
            buttonAceptar.Name = "buttonAceptar";
            buttonAceptar.Size = new Size(112, 29);
            buttonAceptar.TabIndex = 4;
            buttonAceptar.Text = "Aceptar";
            buttonAceptar.UseVisualStyleBackColor = true;
            buttonAceptar.Click += buttonAceptar_Click;
            // 
            // buttonCerrar
            // 
            buttonCerrar.Location = new Point(93, 240);
            buttonCerrar.Name = "buttonCerrar";
            buttonCerrar.Size = new Size(87, 29);
            buttonCerrar.TabIndex = 5;
            buttonCerrar.Text = "Cancelar";
            buttonCerrar.UseVisualStyleBackColor = true;
            buttonCerrar.Click += buttonCerrar_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 9);
            label3.Name = "label3";
            label3.Size = new Size(263, 28);
            label3.TabIndex = 6;
            label3.Text = "¡Bienvenido!";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(60, 32);
            label4.Name = "label4";
            label4.Size = new Size(170, 66);
            label4.TabIndex = 7;
            label4.Text = "Por favor, Introduce Usuario y Contraseña";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(287, 338);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(buttonCerrar);
            Controls.Add(buttonAceptar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(passwordBox);
            Controls.Add(userBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio de sesion";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox userBox;
        private TextBox passwordBox;
        private Label label1;
        private Label label2;
        private Button buttonAceptar;
        private Button buttonCerrar;
        private Label label3;
        private Label label4;
    }
}
