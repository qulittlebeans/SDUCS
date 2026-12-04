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
    public partial class FormLookBorrow : Form
    {
        public FormLookBorrow()
        {
            InitializeComponent();
        }

        private void LoadBorrowInfo()
        {

            dgv.Rows.Clear();
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_Borrow";
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(),
                    reader[5].ToString(), reader[6].ToString());

            }
            reader.Close();
            class_1.Class1Close();
        }
        private void FromLookBorrow_Load(object sender, EventArgs e)
        {
            //加载租借信息
            LoadBorrowInfo();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //书名 姓名
            string key = txtKey.Text;

            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_Borrow where Bname like '%{key}%' or Uname like '%{key}%' ";

            dgv.Rows.Clear();
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(),
                                   reader[5].ToString(), reader[6].ToString());
            }
            reader.Close();
            class_1.Class1Close();
        }
    }
}
