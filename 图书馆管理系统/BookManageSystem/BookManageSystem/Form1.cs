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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //用户的账号和姓名
        public static int id;
        public static string name;
        //管理员登陆的方法
        private void AdminLogin()
        {
            //获取账号密码   去数据库对比
            int id = int.Parse(txtid.Text);
            string pwd = txtPassword.Text;
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_Admin where AdminID ='{id}' and Pwd='{pwd}'";
            SqlDataReader reader = class_1.read(sql);
            if (reader.Read() == true)
            {
                //读取到了说明表里面有该用户的信息
                //登陆成功
                Form1.id = id;
                sql = $"select [Name] from T_Admin where AdminID ={id}";
                reader = class_1.read(sql);
                reader.Read();
                Form1.name = reader[0].ToString();

                txtid.Text = "";
                txtPassword.Text = "";

                reader.Close();
                class_1.Class1Close();
                //登陆成功
                FormAdmin form = new FormAdmin();
                form.ShowDialog();
            }
            else
            {
                //登录失败
                MessageBox.Show("账号或密码不存在", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            }


        }
        //用户登录
        private void Userlogin()
        {
            //获取账号密码   去数据库对比
            int id = int.Parse(txtid.Text);
            string pwd = txtPassword.Text;
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_User where Uid ='{id}' and Pwd='{pwd}'";
            SqlDataReader reader = class_1.read(sql);
            if (reader.Read() == true)
            {
                //判断是否有登录权限
                string sqlStatus = $"select Used from T_User where [Uid]={int.Parse(txtid.Text)}";
                reader = class_1.read(sqlStatus);
                reader.Read();
                if ((bool)reader[0] != true)
                {
                    MessageBox.Show("该账号没有登录权限！\n\r请联系管理员", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    return;
                }


                //读取到了说明表里面有该用户的信息
                //登陆成功
                Form1.id = id;
                sql = $"select Uname from T_User where [Uid] ={id}";
                reader = class_1.read(sql);
                reader.Read();
                Form1.name = reader[0].ToString();

                txtid.Text = "";
                txtPassword.Text = "";

                reader.Close();
                class_1.Class1Close();
                //登陆成功
                FormUser form = new FormUser();
                form.ShowDialog();
            }
            else
            {
                //登录失败
                MessageBox.Show("账号或密码不存在", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            }

        }

        private void btnLogon_Click(object sender, EventArgs e)
        {
            FormLogon form = new FormLogon();
            form.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
           if( DialogResult.Yes == MessageBox.Show("是否确认退出", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                //退出
                this.Close();
            }


        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //判断文本框是否有内容
            if(txtid.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("填写信息不全", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                return;
            }

            //判断登录的是用户还是管理员
            if (rbtnAdmin.Checked == true)
            {
                AdminLogin();
            }
            if (rbtnUser.Checked == true)
            {
                Userlogin();
            }
        }
    }
}
