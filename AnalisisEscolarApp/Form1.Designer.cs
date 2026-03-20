namespace AnalisisEscolarApp
{
    partial class Form1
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
            txtCalificaciones = new TextBox();
            btnAnalizar = new Button();
            txtReporte = new RichTextBox();
            SuspendLayout();
            // 
            // txtCalificaciones
            // 
            txtCalificaciones.BackColor = Color.MistyRose;
            txtCalificaciones.Location = new Point(33, 30);
            txtCalificaciones.Multiline = true;
            txtCalificaciones.Name = "txtCalificaciones";
            txtCalificaciones.ScrollBars = ScrollBars.Vertical;
            txtCalificaciones.Size = new Size(300, 70);
            txtCalificaciones.TabIndex = 0;
            // 
            // btnAnalizar
            // 
            btnAnalizar.BackColor = Color.MediumPurple;
            btnAnalizar.Location = new Point(33, 142);
            btnAnalizar.Name = "btnAnalizar";
            btnAnalizar.Size = new Size(150, 40);
            btnAnalizar.TabIndex = 1;
            btnAnalizar.Text = "Analizar Grupo";
            btnAnalizar.UseVisualStyleBackColor = false;
            btnAnalizar.Click += button1_Click;
            // 
            // txtReporte
            // 
            txtReporte.BackColor = Color.MistyRose;
            txtReporte.Location = new Point(33, 233);
            txtReporte.Name = "txtReporte";
            txtReporte.Size = new Size(529, 205);
            txtReporte.TabIndex = 2;
            txtReporte.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(txtReporte);
            Controls.Add(btnAnalizar);
            Controls.Add(txtCalificaciones);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCalificaciones;
        private Button btnAnalizar;
        private RichTextBox txtReporte;
    }
}
