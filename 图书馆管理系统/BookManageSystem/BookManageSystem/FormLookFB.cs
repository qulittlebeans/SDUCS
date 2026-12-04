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

namespace BookManageSystem
{
    public partial class FormLookFB : Form
    {
        public FormLookFB()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormLookFB_Load(object sender, EventArgs e)
        {
            //反馈表信息显示到网格里
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_FeedBack";
            SqlDataReader reader = class_1.read(sql);

            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString());
            }

            reader.Close();
            class_1.Class1Close();

        }
    }
}
