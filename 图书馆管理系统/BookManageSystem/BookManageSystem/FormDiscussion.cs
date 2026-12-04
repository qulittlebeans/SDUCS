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
    public partial class FormDiscussion : Form
    {
        public FormDiscussion()
        {
            InitializeComponent();
        }

        private void LoadDiscussion()
        {

            dgv.Rows.Clear();
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_Discussion";
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(),
                    reader[5].ToString(), reader[6].ToString(), reader[7].ToString());

            }
            reader.Close();
            class_1.Class1Close();
        }
        private void LoadMyBook()
        {
           // dgv.Rows.Clear();
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select Bid from T_Borrow where [Uid]={Form1.id}";
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                cobId.Items.Add(reader[0].ToString());
            }
            reader.Close();
            class_1.Class1Close();
        }
        private void FormDiscussion_Load(object sender, EventArgs e)
        {
            //登录者类型
            if (Form1.id.ToString().Length == 8)
            {
                //Y用户在登陆
                btnDelete.Visible = false;
            }
            else
            {
                //guanliyuan
                btnSend.Visible = false;
            }

            //评论信息全部显示到网格中
            LoadDiscussion();

            //自己借的书   id加载到组合框
            LoadMyBook();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            //检查控件内容
            if (lblID.Text == "NULL" || txtWords.Text == "" || cobId.Text == "" || cobScore.Text == "")
            {
                //有空项
                MessageBox.Show("有空项！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //添加评论
            int Bid = int.Parse(cobId.Text);
            string Bname = lblID.Text;
            int id = Form1.id;
            string name = Form1.name;
            string words = txtWords.Text;
            DateTime date = DateTime.Now;
            string score = cobScore.Text;
            int key = 0;
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select [key] from T_Discussion where [key] ={key}";
            SqlDataReader reader = class_1.read(sql);

            while (true)
            {//找唯一的KEY

                key++;
                sql= $"select [key] from T_Discussion where [key] ={key}";
                reader = class_1.read(sql);
                reader.Read();

                if (!reader.HasRows)
                {
                    break;
                }

            }

            //添加评论
            string sqlInsert = $"insert T_Discussion values('{key}','{Bid}','{Bname}','{id}','{name}','{words}','{date}','{score}')";
            if (class_1.Execute(sqlInsert) > 0)
            {
                //发表成功
                MessageBox.Show("评论发表成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                //failure
                MessageBox.Show("评论发表失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LoadDiscussion();
            reader.Close();
            class_1.Class1Close();
        }

        private void cobId_TextChanged(object sender, EventArgs e)
        {
            //获取当前选中的图书编号
            int id = int.Parse(cobId.Text);

            //通过编号到表里面获取书名
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select Bname from T_Book where Bid ={id}";
            SqlDataReader reader = class_1.read(sql);
            reader.Read();
            string name = reader[0].ToString();
            lblID.Text = name;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //判断选中的内容是否有效
            if (dgv.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("选中无效数据！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //删除操作
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"delete T_Discussion where [key] ={int.Parse(dgv.CurrentRow.Cells[0].Value.ToString())}";
            if (class_1.Execute(sql) > 0)
            {
                //删除成功
                MessageBox.Show("删除成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("删除失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            LoadDiscussion();
            class_1.Class1Close();
        }
    }
}
