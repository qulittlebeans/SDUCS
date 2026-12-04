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
    public partial class FormReturnBook : Form
    {
        public FormReturnBook()
        {
            InitializeComponent();
        }
        private void LoadBorrowInfo()
        {

            dgv.Rows.Clear();
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_Borrow where [Uid]= '{Form1.id}'";
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(),
                    reader[5].ToString(), reader[6].ToString());

            }
            reader.Close();
            class_1.Class1Close();
        }


        private void FormReturnBook_Load(object sender, EventArgs e)
        {
            //显示租借信息
            LoadBorrowInfo();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //检查当前选中行是否是空
            if (dgv.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("未选中数据", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //图书库存增加 删除租借信息
            int key = int.Parse(dgv.CurrentRow.Cells[0].Value.ToString());
            Class1 class_1 = new Class1();
            class_1.connect();

            string sqlDelete = $"delete T_Borrow where [key] ='{key}'";
            string sqlUpdate = $"update T_Book set Num=Num+{int.Parse(dgv.CurrentRow.Cells[6].Value.ToString())} where Bid ={int.Parse(dgv.CurrentRow.Cells[3].Value.ToString())}";
            if(class_1.Execute(sqlUpdate)+class_1.Execute(sqlDelete ) >= 2)
            {
                //成功
                class_1.Class1Close();
                MessageBox.Show("归还成功", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBorrowInfo();
            }
            else
            {
                //failure
                class_1.Class1Close();
                MessageBox.Show("归还失败", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
