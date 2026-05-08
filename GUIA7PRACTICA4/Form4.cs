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
    public partial class Form4 : Form
    {
        private SqlConnection conn1;

        public Form4()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();
            conn1 = new SqlConnection(cn.cadena);
            conn1.Open();
        }

        private void insertarMateria_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Materia VALUES (@Cod, @Nom, @UV, @Pre)";

            using (SqlCommand cmd = new SqlCommand(query, conn1))
            {
                cmd.Parameters.AddWithValue("@Cod", txtCodMateria.Text);
                cmd.Parameters.AddWithValue("@Nom", txtNombreMateria.Text);
                cmd.Parameters.AddWithValue("@UV", txtUV.Text);
                cmd.Parameters.AddWithValue("@Pre", txtPrereq.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Materia agregada");
            }
        }

        private void buscarMateria_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Materia WHERE CodigoMateria=@Cod";

            SqlCommand cmd = new SqlCommand(query, conn1);
            cmd.Parameters.AddWithValue("@Cod", txtCodMateria.Text);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtNombreMateria.Text = dr["NombreMateria"].ToString();
                txtUV.Text = dr["UV"].ToString();
                txtPrereq.Text = dr["Prerequisitos"].ToString();
            }
            else
            {
                MessageBox.Show("No encontrada");
            }

            dr.Close();
        }

        private void modificarMateria_Click(object sender, EventArgs e)
        {
            string query = @"UPDATE Materia SET 
                     NombreMateria=@Nom,
                     UV=@UV,
                     Prerequisitos=@Pre
                     WHERE CodigoMateria=@Cod";

            using (SqlCommand cmd = new SqlCommand(query, conn1))
            {
                cmd.Parameters.AddWithValue("@Cod", txtCodMateria.Text);
                cmd.Parameters.AddWithValue("@Nom", txtNombreMateria.Text);
                cmd.Parameters.AddWithValue("@UV", txtUV.Text);
                cmd.Parameters.AddWithValue("@Pre", txtPrereq.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Materia actualizada");
            }
        }

        private void eliminarMateria_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Eliminar materia?", "Confirmar", MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                string query = "DELETE FROM Materia WHERE CodigoMateria=@Cod";

                using (SqlCommand cmd = new SqlCommand(query, conn1))
                {
                    cmd.Parameters.AddWithValue("@Cod", txtCodMateria.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Materia eliminada");
                }
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1(); // o el nombre de tu menú
            menu.Show();
            this.Hide();
        }
    }
}
