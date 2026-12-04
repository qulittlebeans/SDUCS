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
    public partial class FormUpdatePwd_User : Form
    {
        public FormUpdatePwd_User()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //需要返回的可能
            if (txtNewPwd.Text == "" || txtOKPwd.Text == "" || txtOldPwd.Text == "")
            {
                MessageBox.Show("有空项", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNewPwd.Text != txtOKPwd.Text)
            {
                MessageBox.Show("两次输入不一致", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //原密码是否与数据库匹配
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select Pwd from T_User where [Uid]='{Form1.id}'";
            SqlDataReader reader = class_1.read(sql);

            reader.Read();
            if (reader[0].ToString() != txtOldPwd.Text)
            {
                MessageBox.Show("原密码输入不正确", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //修改密码
                sql = $"update T_User set Pwd ='{txtOKPwd.Text}' where [Uid]='{Form1.id}'";
                if (class_1.Execute(sql) > 0)
                {
                    MessageBox.Show("修改成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    reader.Close();
                    class_1.Class1Close();
                    this.Close();

                }
                else
                {
                    MessageBox.Show("修改失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch
            {
                MessageBox.Show("ERROR！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
