namespace Evaluacion_4
{
    partial class PanelForm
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
            label3 = new Label();
            buttonAgregarTarea = new Button();
            buttonExitPanel = new Button();
            textBoxTareas = new TextBox();
            buttonLimpiar = new Button();
            SuspendLayout();
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(7, 9);
            label3.Name = "label3";
            label3.Size = new Size(214, 72);
            label3.TabIndex = 7;
            label3.Text = "Bienvenido Administrador!";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // buttonAgregarTarea
            // 
            buttonAgregarTarea.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAgregarTarea.Location = new Point(54, 93);
            buttonAgregarTarea.Name = "buttonAgregarTarea";
            buttonAgregarTarea.Size = new Size(112, 33);
            buttonAgregarTarea.TabIndex = 8;
            buttonAgregarTarea.Text = "Agregar tarea";
            buttonAgregarTarea.UseVisualStyleBackColor = true;
            buttonAgregarTarea.Click += buttonAgregarTarea_Click;
            // 
            // buttonExitPanel
            // 
            buttonExitPanel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonExitPanel.Location = new Point(12, 411);
            buttonExitPanel.Name = "buttonExitPanel";
            buttonExitPanel.Size = new Size(94, 27);
            buttonExitPanel.TabIndex = 9;
            buttonExitPanel.Text = "Cerrar sesion";
            buttonExitPanel.UseVisualStyleBackColor = true;
            buttonExitPanel.Click += buttonExitPanel_Click;
            // 
            // textBoxTareas
            // 
            textBoxTareas.Location = new Point(227, 12);
            textBoxTareas.Multiline = true;
            textBoxTareas.Name = "textBoxTareas";
            textBoxTareas.ReadOnly = true;
            textBoxTareas.ScrollBars = ScrollBars.Vertical;
            textBoxTareas.Size = new Size(271, 366);
            textBoxTareas.TabIndex = 10;
            textBoxTareas.TextChanged += textBoxTareas_TextChanged;
            // 
            // buttonLimpiar
            // 
            buttonLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonLimpiar.Location = new Point(404, 384);
            buttonLimpiar.Name = "buttonLimpiar";
            buttonLimpiar.Size = new Size(94, 27);
            buttonLimpiar.TabIndex = 11;
            buttonLimpiar.Text = "Limpiar tareas";
            buttonLimpiar.UseVisualStyleBackColor = true;
            buttonLimpiar.Click += buttonLimpiar_Click;
            // 
            // PanelForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 450);
            Controls.Add(buttonLimpiar);
            Controls.Add(textBoxTareas);
            Controls.Add(buttonExitPanel);
            Controls.Add(buttonAgregarTarea);
            Controls.Add(label3);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "PanelForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Panel de Administrador";
            FormClosed += Panel_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Button buttonAgregarTarea;
        private Button buttonExitPanel;
        private TextBox textBoxTareas;
        private Button buttonLimpiar;
    }
}