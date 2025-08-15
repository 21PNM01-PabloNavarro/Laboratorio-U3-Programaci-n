using System;
//Insertar librerias de conexion
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WebForms;

namespace Guia1_ConexionSql
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=PABLO2007\SQLEXPRESS; Initial Catalog=Lab3; Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
            ObteneRegistros();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conexion = new SqlConnection(@"Data Source=PABLO2007\SQLEXPRESS; Initial Catalog=Lab3; Integrated Security=True");
            conexion.Open();
            MessageBox.Show("Conexion Exitosa!!!");
            conexion.Close();
            MessageBox.Show("Se cerro la conexion");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
                {
                    MessageBox.Show("Llene los campos necesarios");
                }
                else
                {
                    conn.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("insert into articulos(nombre, precio, stock) values('" + textBox1.Text + "', '" + textBox2.Text + "', '" + textBox3.Text + "')", conn);
                    sda.SelectCommand.ExecuteNonQuery();
                    conn.Close();
                    MessageBox.Show("Producto Almacenados correctamenete");
                    ObteneRegistros();
                    limpiar();
                }
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Error de Sql verificar" + ex.ToString());
            }
        }
        //Metodo
        private void ObteneRegistros()
        {
            SqlDataAdapter da = new SqlDataAdapter("select*from articulos", conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "nombre");
            dataGridView1.DataSource = ds.Tables["nombre"].DefaultView;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //realizar la consulta para visualizar el registro
            string sql = "SELECT * FROM articulos WHERE ID=" + textBox4.Text;
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            SqlDataReader reader;
            conn.Open();

            try
            {
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    textBox4.Text = reader[0].ToString();
                    textBox1.Text = reader[1].ToString();
                    textBox2.Text = reader[2].ToString();
                    textBox3.Text = reader[3].ToString();
                }
                else
                    MessageBox.Show("Ningun regitro encontrado con el ID");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
            finally
            {
                conn.Close();
            }
            textBox4.Text = "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string sql = "DELETE FROM articulos WHERE ID=" + textBox5.Text;

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            conn.Open();

            try
            {
                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    MessageBox.Show("Registro eliminado Correctamente");
                    ObteneRegistros();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
            }
            finally { conn.Close(); }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Reporte1 rm1 = new Reporte1();
            rm1.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void limpiar()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.RowCount != 0) 
            {
                int fila = dataGridView1.CurrentCell.RowIndex;
                textBox1.Text = dataGridView1[1, fila].Value.ToString();
                textBox2.Text = dataGridView1[2, fila].Value.ToString();
                textBox3.Text = dataGridView1[3, fila].Value.ToString();
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount != 0)  // Verifica si el DataGridView tiene filas.
            {
                int indice = dataGridView1.CurrentRow.Index; // Obtiene el índice de la fila seleccionada.
                dataGridView1.Rows[indice].Cells[1].Value = textBox1.Text; // Actualiza la celda 0 con el texto de 'txtNombre'.
                dataGridView1.Rows[indice].Cells[2].Value = textBox2.Text;  // Actualiza la celda 1 con el texto de 'txtGrado'.
                dataGridView1.Rows[indice].Cells[3].Value = textBox3.Text; // Actualiza la celda 2 con el texto de 'txtSeccion'.
                MessageBox.Show("Producto Modificado.", "Mensaje");
                limpiar();
            }
        }
    }
}
