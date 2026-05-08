namespace GUIA7PRACTICA4
{
    partial class Form4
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
            this.eliminarMateria = new System.Windows.Forms.Button();
            this.modificarMateria = new System.Windows.Forms.Button();
            this.buscarMateria = new System.Windows.Forms.Button();
            this.insertarMateria = new System.Windows.Forms.Button();
            this.txtPrereq = new System.Windows.Forms.TextBox();
            this.txtUV = new System.Windows.Forms.TextBox();
            this.txtNombreMateria = new System.Windows.Forms.TextBox();
            this.txtCodMateria = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // eliminarMateria
            // 
            this.eliminarMateria.Location = new System.Drawing.Point(505, 405);
            this.eliminarMateria.Name = "eliminarMateria";
            this.eliminarMateria.Size = new System.Drawing.Size(75, 23);
            this.eliminarMateria.TabIndex = 7;
            this.eliminarMateria.Text = "Eliminar";
            this.eliminarMateria.UseVisualStyleBackColor = true;
            this.eliminarMateria.Click += new System.EventHandler(this.eliminarMateria_Click);
            // 
            // modificarMateria
            // 
            this.modificarMateria.Location = new System.Drawing.Point(378, 405);
            this.modificarMateria.Name = "modificarMateria";
            this.modificarMateria.Size = new System.Drawing.Size(75, 23);
            this.modificarMateria.TabIndex = 6;
            this.modificarMateria.Text = "Modificar";
            this.modificarMateria.UseVisualStyleBackColor = true;
            this.modificarMateria.Click += new System.EventHandler(this.modificarMateria_Click);
            // 
            // buscarMateria
            // 
            this.buscarMateria.Location = new System.Drawing.Point(250, 405);
            this.buscarMateria.Name = "buscarMateria";
            this.buscarMateria.Size = new System.Drawing.Size(75, 23);
            this.buscarMateria.TabIndex = 5;
            this.buscarMateria.Text = "Buscar";
            this.buscarMateria.UseVisualStyleBackColor = true;
            this.buscarMateria.Click += new System.EventHandler(this.buscarMateria_Click);
            // 
            // insertarMateria
            // 
            this.insertarMateria.Location = new System.Drawing.Point(132, 405);
            this.insertarMateria.Name = "insertarMateria";
            this.insertarMateria.Size = new System.Drawing.Size(75, 23);
            this.insertarMateria.TabIndex = 4;
            this.insertarMateria.Text = "Insertar";
            this.insertarMateria.UseVisualStyleBackColor = true;
            this.insertarMateria.Click += new System.EventHandler(this.insertarMateria_Click);
            // 
            // txtPrereq
            // 
            this.txtPrereq.Location = new System.Drawing.Point(120, 193);
            this.txtPrereq.Name = "txtPrereq";
            this.txtPrereq.Size = new System.Drawing.Size(100, 22);
            this.txtPrereq.TabIndex = 11;
            // 
            // txtUV
            // 
            this.txtUV.Location = new System.Drawing.Point(120, 135);
            this.txtUV.Name = "txtUV";
            this.txtUV.Size = new System.Drawing.Size(100, 22);
            this.txtUV.TabIndex = 10;
            // 
            // txtNombreMateria
            // 
            this.txtNombreMateria.Location = new System.Drawing.Point(120, 85);
            this.txtNombreMateria.Name = "txtNombreMateria";
            this.txtNombreMateria.Size = new System.Drawing.Size(100, 22);
            this.txtNombreMateria.TabIndex = 9;
            // 
            // txtCodMateria
            // 
            this.txtCodMateria.Location = new System.Drawing.Point(120, 28);
            this.txtCodMateria.Name = "txtCodMateria";
            this.txtCodMateria.Size = new System.Drawing.Size(100, 22);
            this.txtCodMateria.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 16);
            this.label4.TabIndex = 18;
            this.label4.Text = "Prerequisitos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 16);
            this.label3.TabIndex = 17;
            this.label3.Text = "UV";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 16);
            this.label2.TabIndex = 16;
            this.label2.Text = "NombreMateria";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 16);
            this.label1.TabIndex = 15;
            this.label1.Text = "CodMateria";
            // 
            // btnRegresar
            // 
            this.btnRegresar.Location = new System.Drawing.Point(673, 362);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(75, 23);
            this.btnRegresar.TabIndex = 19;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRegresar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPrereq);
            this.Controls.Add(this.txtUV);
            this.Controls.Add(this.txtNombreMateria);
            this.Controls.Add(this.txtCodMateria);
            this.Controls.Add(this.eliminarMateria);
            this.Controls.Add(this.modificarMateria);
            this.Controls.Add(this.buscarMateria);
            this.Controls.Add(this.insertarMateria);
            this.Name = "Form4";
            this.Text = "Form4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button eliminarMateria;
        private System.Windows.Forms.Button modificarMateria;
        private System.Windows.Forms.Button buscarMateria;
        private System.Windows.Forms.Button insertarMateria;
        private System.Windows.Forms.TextBox txtPrereq;
        private System.Windows.Forms.TextBox txtUV;
        private System.Windows.Forms.TextBox txtNombreMateria;
        private System.Windows.Forms.TextBox txtCodMateria;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRegresar;
    }
}