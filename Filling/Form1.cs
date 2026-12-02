using System.Data.SqlClient;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Filling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var _con = new SqlConnection("TrustServerCertificate=True;" +
                " Integrated Security = SSPI;" +
                " Persist Security Info = False;" +
                " Initial Catalog = KirillSchool;" +
                " Data Source = KLABSQLW19S1,49172");
            var _adapter = new SqlDataAdapter("Select * from Student", _con);
            var _dt = new DataTable();
            _con.Open();
            _adapter.Fill(_dt );
            dataGridView1.DataSource = _dt;

        }
    }
}
