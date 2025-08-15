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

namespace Guia1_ConexionSql
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=PABLO2007\SQLEXPRESS; Initial Catalog=Lab3; Integrated Security=True");
            con.Open();
            string query = "SELECT count(*) from loginapp where username=@username and passsword=@passsword";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@username", textBox1.Text);
            cmd.Parameters.AddWithValue("@passsword", textBox2.Text);
            int count = (int) cmd.ExecuteScalar() ;
            con.Close();

            if (count>0)
            {
                MessageBox.Show("Ingreso Exitoso!", "Navarro&Miranda S.A.", MessageBoxButtons.OK,MessageBoxIcon.Information);
                Form1 a = new Form1();
                this.Hide();
                a.ShowDialog();
                this.Close();

            }
            else
            {
                    MessageBox.Show("Usuario o contraseña incorrectos", "Navarro&Miranda S.A.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
            this.Close();
        }
    }
}
