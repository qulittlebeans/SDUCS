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
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void 退出登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否确认退出", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                //退出
                this.Close();
            }
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            //窗体加载事件
            this.label1.Text = $"管理员：{Form1.name}    {Form1.id}";
        }

        private void 注销账号ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //从数据库中删除登录账号的信息
            if (DialogResult.Yes == MessageBox.Show("是否确认注销账号", "消息", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                //删除
                //获取要注销的账号
                int id = Form1.id;
                Class1 class_1 = new Class1();
                class_1.connect();
                string sql = $"delete T_Admin where [AdminID] ='{id}'";
                if (class_1.Execute(sql) > 0)
                {
                    //删除成功
                    MessageBox.Show("注销账号成功！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    class_1.Class1Close();
                    this.Close();
                }
                else
                {
                    //delete fail
                    MessageBox.Show("注销账号失败！", "消息", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    class_1.Class1Close();
                }
            }
        }

        private void 修改密码ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUpdatedPwd form = new FormUpdatedPwd();
            form.ShowDialog();
        }

        private void 添加图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddBook form = new FormAddBook();
            form.ShowDialog();
        }

        private void 修改图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormManage form = new FormManage();
            form.ShowDialog();
        }

        private void 下架图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormManage form = new FormManage();
            form.ShowDialog();
        }

        private void 搜索图书ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormManage form = new FormManage();
            form.ShowDialog();
        }

        private void 查看用户租借情况ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLookBorrow form = new FormLookBorrow();
            form.ShowDialog();


        }

        private void 用户信息管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLookUser form = new FormLookUser();
            form.ShowDialog();
        }

        private void 图书评价管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDiscussion form = new FormDiscussion();
            form.ShowDialog();
        }

        private void 消息管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLookFB form = new FormLookFB();
            form.ShowDialog();
        }

        private void 个人信息管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
