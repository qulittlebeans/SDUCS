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
    public partial class FormManage : Form
    {
        public FormManage()
        {
            InitializeComponent();
        }
        //图书信息 用于修改
        public static int Bid;
        public static string Bname;
        public static string Author;
        public static string Publisher;
        public static string PubDate;
        public static string Type;
        public static int Num;
        public static float Price;
        public static string Introduce;






        private void LoadBooks()
        {
            dgv.Rows.Clear();
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_Book ";
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(),
                    reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8].ToString(), reader[9].ToString());
            }
            reader.Close();
            class_1.Class1Close();
        }

        
        
        private void FormManage_Load(object sender, EventArgs e)
        {
            //在窗体加载的同时 把数据库中的图书信息显示在表格里
            LoadBooks();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dgv.CurrentRow==null || dgv.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("选中无效数据", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id = dgv.CurrentRow.Cells[0].Value.ToString();//当前选中图书的编号
            string name = dgv.CurrentRow.Cells[1].Value.ToString();//当前选中的图书名字

            lblID.Text = id;
            lblName.Text = name;



            //==================================
            Bid = int.Parse(dgv.CurrentRow.Cells[0].Value.ToString());
            Bname = dgv.CurrentRow.Cells[1].Value.ToString();
            Author = dgv.CurrentRow.Cells[2].Value.ToString();
            Publisher = dgv.CurrentRow.Cells[3].Value.ToString();
            PubDate = dgv.CurrentRow.Cells[4].Value.ToString();
            Type = dgv.CurrentRow.Cells[5].Value.ToString();
            Num = int.Parse(dgv.CurrentRow.Cells[7].Value.ToString());
            Price = float.Parse(dgv.CurrentRow.Cells[6].Value.ToString());
            Introduce = dgv.CurrentRow.Cells[8].Value.ToString();






        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (lblName.Text == "NULL")
            {
                MessageBox.Show("未选中图书！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //获取到图书的编号
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select Introduction from T_Book where Bid ='{lblID.Text}'";
            SqlDataReader reader = class_1.read(sql);
            reader.Read();
            string introduce = reader[0].ToString();

            //显示简介
            MessageBox.Show(introduce, $"{lblName.Text}的简介", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //拿到关键字
            string key = txtKey.Text.Trim();

            //模糊查询
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select * from T_Book where Bname like '%{key}%' or Author like'%{key}%' or Publisher like '%{key}%' ";
            SqlDataReader reader = class_1.read(sql);//实例化读取器
            //清空表格
            dgv.Rows.Clear();
            //结果显示

            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(),
                    reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8].ToString(), reader[9].ToString());
            }
            reader.Close();
            class_1.Class1Close();

            

            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //获取到当前选中的图书编号 
            if (lblID.Text == "NULL")
            {
                MessageBox.Show("未选中图书！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //删除对应的数据
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"delete T_book where Bid ='{int.Parse(lblID.Text)}'";
            if (class_1.Execute(sql) > 0)
            { //两个对应的lbl数据的修改改为NULL
                lblID.Text = "NULL";
                lblName.Text = "NULL";
                LoadBooks();
                class_1.Class1Close();
                MessageBox.Show("下架成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
            {
                class_1.Class1Close();
                MessageBox.Show("删除失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

            //更新表格数据

        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormUpdateBook form = new FormUpdateBook();
            form.ShowDialog();
        }
    }
}
