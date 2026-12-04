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
    public partial class FormLookUser : Form
    {
        public FormLookUser()
        {
            InitializeComponent();
        }

        private void LoadUserInfo()
        {
            dgv.Rows.Clear();
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select Uid,Uname,Sex,IDCard,Tel,Used from T_User";
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(),
                    reader[5].ToString());

            }
            reader.Close();
            class_1.Class1Close();
        }

        private void FormLookUser_Load(object sender, EventArgs e)
        {
            //显示用户信息
            LoadUserInfo();
            if (dgv.Rows.Count > 1)
            {
                lblID.Text = dgv.CurrentRow.Cells[0].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadUserInfo();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //used改成0 1
            if (lblID.Text == "NULL")
            {
                MessageBox.Show("未选中用户", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"update T_User set Used =0 where [Uid] ={int.Parse(lblID.Text)}";
            if (class_1.Execute(sql) > 0)
            {
                //stop using
                class_1.Class1Close();
                MessageBox.Show("用户被暂停使用登录系统", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadUserInfo();
            }
            else
            {
                class_1.Class1Close();
                MessageBox.Show("操作失败", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //used改成0 1
            if (lblID.Text == "NULL")
            {
                MessageBox.Show("未选中用户", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"update T_User set Used =1 where [Uid] ={int.Parse(lblID.Text)}";
            if (class_1.Execute(sql) > 0)
            {
                //stop using
                class_1.Class1Close();
                MessageBox.Show("用户被允许使用登录系统", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadUserInfo();
            }
            else
            {
                class_1.Class1Close();
                MessageBox.Show("操作失败", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            lblID.Text = dgv.CurrentRow.Cells[0].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //获取关键字
            string key = txtKey.Text.Trim();
            dgv.Rows.Clear();
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select Uid,Uname,Sex,IDCard,Tel,Used from T_User where Uname like '%{key}%' or Sex like '%{key}%' or Used like '%{key}%' ";

            
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(),
                    reader[5].ToString());
            }
            reader.Close();
            class_1.Class1Close();
        }
    }
}
