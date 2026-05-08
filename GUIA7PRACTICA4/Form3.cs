using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUIA7PRACTICA4
{

    public partial class Form3 : Form
    {
        private SqlConnection conn1;

        public Form3()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();
            conn1 = new SqlConnection(cn.cadena);
            conn1.Open();
        }

        private void insertarAlumno_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Alumno VALUES (@Cod, @PN, @SN, @PA, @SA, @Edad, @Dir)";

            using (SqlCommand cmd = new SqlCommand(query, conn1))
            {
                cmd.Parameters.AddWithValue("@Cod", txtCodAlumno.Text);
                cmd.Parameters.AddWithValue("@PN", txtPNombre.Text);
                cmd.Parameters.AddWithValue("@SN", txtSNombre.Text);
                cmd.Parameters.AddWithValue("@PA", txtPApellido.Text);
                cmd.Parameters.AddWithValue("@SA", txtSApellido.Text);
                cmd.Parameters.AddWithValue("@Edad", txtEdad.Text);
                cmd.Parameters.AddWithValue("@Dir", txtDireccion.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Alumno agregado");
            }
        }

        private void buscarAlumno_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Alumno WHERE CodigoAlumno = @Cod";

            SqlCommand cmd = new SqlCommand(query, conn1);
            cmd.Parameters.AddWithValue("@Cod", txtCodAlumno.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtPNombre.Text = dr["PrimerNombre"].ToString();
                txtSNombre.Text = dr["SegundoNombre"].ToString();
                txtPApellido.Text = dr["PrimerApellido"].ToString();
                txtSApellido.Text = dr["SegundoApellido"].ToString();
                txtEdad.Text = dr["Edad"].ToString();
                txtDireccion.Text = dr["Direccion"].ToString();
            }
            else
            {
                MessageBox.Show("No encontrado");
            }

            dr.Close();
        }

        private void modificarAlumno_Click(object sender, EventArgs e)
        {
            string query = @"UPDATE Alumno SET 
                    PrimerNombre=@PN, SegundoNombre=@SN,
                    PrimerApellido=@PA, SegundoApellido=@SA,
                    Edad=@Edad, Direccion=@Dir
                    WHERE CodigoAlumno=@Cod";

            using (SqlCommand cmd = new SqlCommand(query, conn1))
            {
                cmd.Parameters.AddWithValue("@Cod", txtCodAlumno.Text);
                cmd.Parameters.AddWithValue("@PN", txtPNombre.Text);
                cmd.Parameters.AddWithValue("@SN", txtSNombre.Text);
                cmd.Parameters.AddWithValue("@PA", txtPApellido.Text);
                cmd.Parameters.AddWithValue("@SA", txtSApellido.Text);
                cmd.Parameters.AddWithValue("@Edad", txtEdad.Text);
                cmd.Parameters.AddWithValue("@Dir", txtDireccion.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Alumno actualizado");
            }
        }

        private void eliminarAlumno_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Eliminar alumno?", "Confirmar", MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                string query = "DELETE FROM Alumno WHERE CodigoAlumno=@Cod";

                using (SqlCommand cmd = new SqlCommand(query, conn1))
                {
                    cmd.Parameters.AddWithValue("@Cod", txtCodAlumno.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Alumno eliminado");
                }
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1(); // o el nombre de tu menú
            menu.Show();
            this.Hide();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
