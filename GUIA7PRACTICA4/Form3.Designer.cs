namespace GUIA7PRACTICA4
{
    partial class Form3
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
            this.insertarAlumno = new System.Windows.Forms.Button();
            this.buscarAlumno = new System.Windows.Forms.Button();
            this.modificarAlumno = new System.Windows.Forms.Button();
            this.eliminarAlumno = new System.Windows.Forms.Button();
            this.txtCodAlumno = new System.Windows.Forms.TextBox();
            this.txtPNombre = new System.Windows.Forms.TextBox();
            this.txtSNombre = new System.Windows.Forms.TextBox();
            this.txtPApellido = new System.Windows.Forms.TextBox();
            this.txtSApellido = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // insertarAlumno
            // 
            this.insertarAlumno.Location = new System.Drawing.Point(127, 415);
            this.insertarAlumno.Name = "insertarAlumno";
            this.insertarAlumno.Size = new System.Drawing.Size(75, 23);
            this.insertarAlumno.TabIndex = 0;
            this.insertarAlumno.Text = "Insertar";
            this.insertarAlumno.UseVisualStyleBackColor = true;
            this.insertarAlumno.Click += new System.EventHandler(this.insertarAlumno_Click);
            // 
            // buscarAlumno
            // 
            this.buscarAlumno.Location = new System.Drawing.Point(245, 415);
            this.buscarAlumno.Name = "buscarAlumno";
            this.buscarAlumno.Size = new System.Drawing.Size(75, 23);
            this.buscarAlumno.TabIndex = 1;
            this.buscarAlumno.Text = "Buscar";
            this.buscarAlumno.UseVisualStyleBackColor = true;
            this.buscarAlumno.Click += new System.EventHandler(this.buscarAlumno_Click);
            // 
            // modificarAlumno
            // 
            this.modificarAlumno.Location = new System.Drawing.Point(373, 415);
            this.modificarAlumno.Name = "modificarAlumno";
            this.modificarAlumno.Size = new System.Drawing.Size(75, 23);
            this.modificarAlumno.TabIndex = 2;
            this.modificarAlumno.Text = "Modificar";
            this.modificarAlumno.UseVisualStyleBackColor = true;
            this.modificarAlumno.Click += new System.EventHandler(this.modificarAlumno_Click);
            // 
            // eliminarAlumno
            // 
            this.eliminarAlumno.Location = new System.Drawing.Point(500, 415);
            this.eliminarAlumno.Name = "eliminarAlumno";
            this.eliminarAlumno.Size = new System.Drawing.Size(75, 23);
            this.eliminarAlumno.TabIndex = 3;
            this.eliminarAlumno.Text = "Eliminar";
            this.eliminarAlumno.UseVisualStyleBackColor = true;
            this.eliminarAlumno.Click += new System.EventHandler(this.eliminarAlumno_Click);
            // 
            // txtCodAlumno
            // 
            this.txtCodAlumno.Location = new System.Drawing.Point(127, 12);
            this.txtCodAlumno.Name = "txtCodAlumno";
            this.txtCodAlumno.Size = new System.Drawing.Size(100, 22);
            this.txtCodAlumno.TabIndex = 4;
            // 
            // txtPNombre
            // 
            this.txtPNombre.Location = new System.Drawing.Point(127, 60);
            this.txtPNombre.Name = "txtPNombre";
            this.txtPNombre.Size = new System.Drawing.Size(100, 22);
            this.txtPNombre.TabIndex = 5;
            // 
            // txtSNombre
            // 
            this.txtSNombre.Location = new System.Drawing.Point(127, 110);
            this.txtSNombre.Name = "txtSNombre";
            this.txtSNombre.Size = new System.Drawing.Size(100, 22);
            this.txtSNombre.TabIndex = 6;
            // 
            // txtPApellido
            // 
            this.txtPApellido.Location = new System.Drawing.Point(127, 168);
            this.txtPApellido.Name = "txtPApellido";
            this.txtPApellido.Size = new System.Drawing.Size(100, 22);
            this.txtPApellido.TabIndex = 7;
            // 
            // txtSApellido
            // 
            this.txtSApellido.Location = new System.Drawing.Point(127, 229);
            this.txtSApellido.Name = "txtSApellido";
            this.txtSApellido.Size = new System.Drawing.Size(100, 22);
            this.txtSApellido.TabIndex = 8;
            // 
            // txtEdad
            // 
            this.txtEdad.Location = new System.Drawing.Point(127, 288);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(100, 22);
            this.txtEdad.TabIndex = 9;
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(127, 346);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(100, 22);
            this.txtDireccion.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "CodAlumno";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(47, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "Nombre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(47, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "SNombre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(47, 174);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "Apellido";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(47, 234);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 16);
            this.label5.TabIndex = 15;
            this.label5.Text = "SApellido";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(47, 288);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 16);
            this.label6.TabIndex = 16;
            this.label6.Text = "Edad";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(47, 346);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 16);
            this.label7.TabIndex = 17;
            this.label7.Text = "Direccion";
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(664, 344);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(75, 23);
            this.btnRegresar.TabIndex = 18;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.txtEdad);
            this.Controls.Add(this.txtSApellido);
            this.Controls.Add(this.txtPApellido);
            this.Controls.Add(this.txtSNombre);
            this.Controls.Add(this.txtPNombre);
            this.Controls.Add(this.txtCodAlumno);
            this.Controls.Add(this.eliminarAlumno);
            this.Controls.Add(this.modificarAlumno);
            this.Controls.Add(this.buscarAlumno);
            this.Controls.Add(this.insertarAlumno);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button insertarAlumno;
        private System.Windows.Forms.Button buscarAlumno;
        private System.Windows.Forms.Button modificarAlumno;
        private System.Windows.Forms.Button eliminarAlumno;
        private System.Windows.Forms.TextBox txtCodAlumno;
        private System.Windows.Forms.TextBox txtPNombre;
        private System.Windows.Forms.TextBox txtSNombre;
        private System.Windows.Forms.TextBox txtPApellido;
        private System.Windows.Forms.TextBox txtSApellido;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnRegresar;
    }
}