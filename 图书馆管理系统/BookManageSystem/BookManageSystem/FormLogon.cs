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
    public partial class FormLogon : Form
    {
        public FormLogon()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FormLogon_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogon_Click(object sender, EventArgs e)
        {
            //注册 先判断文本框是否为空
            if (txtAgainPwd.Text == "" || txtIDCard.Text == "" || txtName.Text == "" ||
                txtTel.Text==""||txtPwd.Text==""||cobSex.Text=="")
            {
                //提示有没有填的项
                MessageBox.Show("填写信息不全", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //空格不算 密码不匹配
            if (txtPwd.Text.Trim() != txtAgainPwd.Text.Trim()){
                MessageBox.Show("两次输入密码不一致", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //zhuce
            //先获取数据库中账号的最大值 然后加1，就是新账号
            Class1 class_1 = new Class1();
            class_1.connect();//连接并打开数据库
            string sql = "select MAX(Uid) from T_User ";
            SqlDataReader reader = class_1.read(sql);
            reader.Read();
            int id =int.Parse( reader[0].ToString());//zhuce注册的账号
            string name = txtName.Text;
            string idCard = txtIDCard.Text;
            string tel = txtTel.Text;
            string sex = cobSex.Text;
            string pwd = txtPwd.Text;
            //添加
            sql = $"insert into T_User values ('{++id}','{name}','{pwd}','{sex}','{idCard}','{tel}','1')";
            if (class_1.Execute(sql) > 0)
            {
                //注册成功
                MessageBox.Show($"恭喜你，注册成功！,您的账号是{id}", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
            else
            {
                //注册失败
                MessageBox.Show("注册失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //关闭数据库
            reader.Close();
            class_1.Class1Close();

        }
    }
}
