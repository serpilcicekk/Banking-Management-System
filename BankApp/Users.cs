using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace BankApp
{
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
            Con = new Functions();
            ShowUsers();
        }
        Functions Con;
        private void ShowUsers()
        {
            string Query = "select * from UsersTbl";
            UsersList.DataSource = Con.GetData(Query);
        }

        private void Users_Load(object sender, EventArgs e)
        {

        }

        private void GenCb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        int Key = 0;
        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (NameTb.Text == "" || PhoneTb.Text == "" || GenCb.SelectedIndex == -1 || RoleTb.Text == "" || PasswordTb.Text == "")
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string Name = NameTb.Text;

                    string Phone = PhoneTb.Text;
                    string Gender = GenCb.SelectedItem.ToString();
                    string Password = PasswordTb.Text;
                    string Role = RoleTb.Text;

                    string Query = "insert into UsersTbl values('{0}','{1}','{2}','{3}','{4}')";
                    Query = string.Format(Query, Name, Phone, Gender, Password, Role);
                    //Query = string.Format(Query, AcNumber, AcName, Phone, Secret, Address);
                    Con.SetData(Query);
                    MessageBox.Show("User created!!!");
                    ShowUsers();
                    ClearFields();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        private void ClearFields()
        {
            NameTb.Text = string.Empty;
            PhoneTb.Text = string.Empty;
            PhoneTb.Text = string.Empty;
            RoleTb.Text = string.Empty;
            PasswordTb.Text = string.Empty;


            //if (AccNumTb.Text == "")
            //{
            //    Key = "";
            //}
            //else
            //{
            //    Key = UsersList.SelectedRows[0].Cells[1].Value.ToString();
            //}
        }

        private void UsersList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            NameTb.Text = UsersList.SelectedRows[0].Cells[1].Value.ToString();
            PhoneTb.Text = UsersList.SelectedRows[0].Cells[2].Value.ToString();
            GenCb.Text = UsersList.SelectedRows[0].Cells[3].Value.ToString();
            PasswordTb.Text = UsersList.SelectedRows[0].Cells[4].Value.ToString();
            RoleTb.Text = UsersList.SelectedRows[0].Cells[5].Value.ToString();

            if (NameTb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(UsersList.SelectedRows[0].Cells[0].Value.ToString());
            }

        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string AcNumber = NameTb.Text;
                    string Phone = PhoneTb.Text;
                    string Gender = GenCb.SelectedItem.ToString();
                    string Password = PasswordTb.Text;
                    string Role = RoleTb.Text;

                    string Query = "update UsersTbl set Uname='{0}',UPhone='{1}', UGender='{2}', UPassword='{3}', Role='{4}' where UId= {5} ";
                    Query = string.Format(Query, Name, Phone, Gender, Password, Role, Key);
                    Con.SetData(Query);
                    MessageBox.Show("User Updated!!!");
                    ShowUsers();
                    ClearFields();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {


                    string Query = "delete UsersTbl  where UId= {0} ";
                    Query = string.Format(Query, Key);
                    Con.SetData(Query);
                    MessageBox.Show("User Deleted!!!");
                    ShowUsers();
                    ClearFields();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Login Obj = new Login();
            Obj.Show();
            this.Hide();
        }

        private void UsDashBtn_Click(object sender, EventArgs e)
        {
            Dashboard Obj = new Dashboard();
            Obj.Show();
            this.Hide();
        }

        private void UsTransBtn_Click(object sender, EventArgs e)
        {
            Users Obj = new Users();
            Obj.Show();
            this.Hide();
        }

        private void UsAcBtn_Click(object sender, EventArgs e)
        {
            Accounts Obj = new Accounts();
            Obj.Show();
            this.Hide();
        }
    }
}
