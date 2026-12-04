using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookManageSystem
{
    public partial class FormAddBook : Form
    {
        public FormAddBook()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //文本框是空的就返回
            if(txtAuthor.Text.Trim()==""||txtID.Text.Trim()==""||txtIntroduction.Text.Trim()==""||
                txtName.Text.Trim()==""||txtNum.Text.Trim()==""||txtPrice.Text.Trim()==""||
                txtType.Text.Trim() == "" || Publisher.Text.Trim() == "" || dtpPBDate.Text.Trim() == "")
            {
                MessageBox.Show("填写信息不全", "消息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //添加图书
            Class1 class_1 = new Class1();
            class_1.connect();
            string sql = $"insert into T_Book values('{int.Parse(txtID.Text)}','{txtName.Text}','{txtAuthor.Text}'," +
                $"'{Publisher.Text}','{dtpPBDate.Value}','{txtType.Text}','{float.Parse(txtPrice.Text)}','{int.Parse(txtNum.Text)}'," +
                $"'{txtIntroduction.Text}','0')";

            try
            { 
                if (class_1.Execute(sql) > 0)
            {
                class_1.Class1Close();
                MessageBox.Show("添加图书成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                class_1.Class1Close();
                MessageBox.Show("添加图书失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            }
            catch
            {
                class_1.Class1Close();
                MessageBox.Show("ERROR！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }
    }
}
