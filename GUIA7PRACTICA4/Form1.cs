using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUIA7PRACTICA4
{
    public partial class Form1 : Form
    {
        //defino una variable de tipo connection
        private SqlConnection conn1;
        //defino una varialbe de tipo Data apapter
        private SqlDataAdapter da1;
        //defino una variable de tipo data reader
        private SqlDataReader dr1;
        //defino una varialbe que contendra la cadena de conexion
        private string sCn1;
        //instancio una variable oledbconection
        OleDbConnection cnn = new OleDbConnection();
        public Form1()
        {
            InitializeComponent();
            //Linea de conexion con el servidor de base de datos sql por oledb
            cnn.ConnectionString = "Provider=SQLOLEDB;Server=(localdb)\\MSSQLLocalDB;Database=BD_6931969;Uid=sa;Pwd=1234";
            //ocultamos el boton modificar
            modificar1.Visible = false;
            //conexion por medio de sqlclient
            conexion cn1 = new
                conexion();
            cn1.conec();
            sCn1 = cn1.cadena;
            conn1 = new SqlConnection(sCn1);
            conn1.Open();
        }

        private void buscar1_Click(object sender, EventArgs e)
        {
            //mostrando los textbox ocultos
            textedad1.Visible = true;
            textnom1.Visible = true;
            textapel1.Visible = true;
            modificar1.Visible = true;
            //Variable que tendra la consulta
            string seleccion;
            // Usar consulta con parametro para evitar errores y SQL injection
            seleccion = "Select * From Participantes where Codigo = @Codigo";
            da1 = new SqlDataAdapter(seleccion, conn1);
            da1.SelectCommand.Parameters.AddWithValue("@Codigo", textcod1.Text);
            dr1 = da1.SelectCommand.ExecuteReader();
            if (dr1.Read())
            {
                textnom1.Text = dr1["Nombres"].ToString().Trim();
                textapel1.Text = dr1["Apellidos"].ToString().Trim();
                textedad1.Text = dr1["Edad"].ToString().Trim();
                MessageBox.Show("Datos encontrados");
            }
            else
            {
                MessageBox.Show("No se encontraron datos");
            }
            if (dr1 != null && !dr1.IsClosed)
            {
                dr1.Close();
            }
        }

        private void modificar1_Click(object sender, EventArgs e)
        {
            // Usar comando parametrizado y la conexión SqlConnection para actualizar
            string actualizar = "UPDATE Participantes SET Nombres = @Nombres, Apellidos = @Apellidos, Edad = @Edad WHERE Codigo = @Codigo";
            using (SqlCommand cmd = new SqlCommand(actualizar, conn1))
            {
                cmd.Parameters.AddWithValue("@Nombres", textnom1.Text);
                cmd.Parameters.AddWithValue("@Apellidos", textapel1.Text);
                cmd.Parameters.AddWithValue("@Edad", textedad1.Text);
                cmd.Parameters.AddWithValue("@Codigo", textcod1.Text);

                int filas = cmd.ExecuteNonQuery();
                if (filas > 0)
                {
                    MessageBox.Show("REGISTRO ACTUALIZADO");
                }
                else
                {
                    MessageBox.Show("No se actualizó ningún registro");
                }
            }

            Reset();
        }

        private void Reset()
        {
            textcod1.Text = "";
            textnom1.Text = "";
            textapel1.Text = "";
            textedad1.Text = "";
            textedad1.Visible = false;
            textnom1.Visible = false;
            textapel1.Visible = false;
            modificar1.Visible = false;
            Form2 formu2 = new Form2();
            //mostramos el form2
            formu2.Show();
            this.Hide();
        }

        private void eliminar1_Click(object sender, EventArgs e)
        {
            // Validar que haya un código ingresado
            if (string.IsNullOrEmpty(textcod1.Text))
            {
                MessageBox.Show("Ingrese un código para eliminar");
                return;
            }

            // Confirmación antes de eliminar
            DialogResult resp = MessageBox.Show("¿Seguro que desea eliminar este registro?",
                                                "Confirmar eliminación",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Warning);

            if (resp == DialogResult.Yes)
            {
                string eliminar = "DELETE FROM Participantes WHERE Codigo = @Codigo";

                using (SqlCommand cmd = new SqlCommand(eliminar, conn1))
                {
                    cmd.Parameters.AddWithValue("@Codigo", textcod1.Text);

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("REGISTRO ELIMINADO");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el registro");
                    }
                }

                Reset();
            }
        }

        private void btnAlumno_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.Show();
            this.Hide(); // opcional: oculta el menú
        }

        private void btnMateria_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            f.Show();
            this.Hide(); // opcional
        }
    }
}
