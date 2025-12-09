using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace WindowsFormsApplication1
{
    public partial class Form2 : Form
    {
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Z:\ИСПб-034\Моделирование и анализ ПО\Кутаева\2 форма\Database11.accdb");
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string FIO = textBox2.Text;
            string Tel = textBox3.Text;
            string Email = textBox4.Text;
            string Adress = textBox5.Text;
            string ins = "INSERT INTO Zakazi VALUES ('" + FIO + "', '" + Tel + "', '" + Email + "', '" + Adress + "')";
            conn.Open();
            OleDbCommand dbCommand = new OleDbCommand(ins, conn);
            if (dbCommand.ExecuteNonQuery() != 1)
                MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
            else
                MessageBox.Show("Данные добавлены", "Внимание!");
            conn.Close();
            Form3 f = new Form3();
            this.Hide();
            f.ShowDialog();
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
