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
    public partial class FormBorrowBook : Form
    {
        public FormBorrowBook()
        {
            InitializeComponent();
        }

        private void LoadBook()
        {
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = "select * from T_Book";
            SqlDataReader reader = class_1.read(sql);
            while (reader.Read())
            {
                dgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(),
                    reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8].ToString(),
                    reader[9].ToString());
            }
            reader.Close();
            class_1.Class1Close();
        }
        private void FormBorrowBook_Load(object sender, EventArgs e)
        {
            //把书籍数据显示到网格空间中
            LoadBook();

            cobNum.Text = "1";
            if (dgv.Rows.Count == 1)
            {
                ;
            }
            else 
            { 
              lblName.Text = dgv.CurrentRow.Cells[1].Value.ToString();
            }
            

        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("选中无效数据", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblName.Text = dgv.CurrentRow.Cells[1].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //
            string name = dgv.CurrentRow.Cells[1].Value.ToString();
            int id= int.Parse(dgv.CurrentRow.Cells[0].Value.ToString());
            int num = int.Parse(cobNum.Text);
            DateTime date = DateTime.Now;
            int key = 1;//需要key是唯一的
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"select [key] from T_Borrow where [key]='{key}'";
            SqlDataReader reader = class_1.read(sql);
            reader.Read();
            //循环读取租界表中的KEY是否有为当前KEY的数据
            while (true)
            {   
                key++;
                sql = $"select [key] from T_Borrow where [key]='{key}'";
                reader = class_1.read(sql);
                reader.Read();
                
                if (!reader.HasRows)
                {
                    break;
                }
            }

            reader.Close();
            //判断库存是否充足
            string sqlFlag = $"select Bid from T_Book where 0<=Num- '{num}' and Bid ='{id}'";
            SqlDataReader reader1 = class_1.read(sqlFlag);
            if (!reader1.Read())
            {
                MessageBox.Show("库存不足，无法租借", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                reader1.Close();
                class_1.Class1Close();
                return;
            }

            //租借  要改图书表和租借表

            string sqlInsert = $"insert into T_Borrow values('{key}','{Form1.id}','{Form1.name}','{id}','{name}','{date}','{num}')";
            string sqlUpdate = $"update T_Book set  Num=Num- '{num}',BorrowCount=BorrowCount+'{num}' where Bid='{id}'";
            if (class_1.Execute(sqlInsert) + class_1.Execute(sqlUpdate) >= 2)
            {
                //租借成功

                class_1.Class1Close();
                MessageBox.Show("租借成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgv.Rows.Clear();
                LoadBook();//更新表格
            }
            else
            {
                class_1.Class1Close();
                MessageBox.Show("租借失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }




        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
