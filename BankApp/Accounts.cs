using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankApp
{
    public partial class Accounts : Form
    {
        public Accounts()
        {
            InitializeComponent();
            Con = new Functions();
            ShowAccounts();
        }
        Functions Con;

        private void ShowAccounts()
        {
            string Query = "select * from AccountTbl";
            AccountList.DataSource = Con.GetData(Query);
        }
        string Key = "";
        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            AccNumTb.Text = AccountList.SelectedRows[0].Cells[0].Value.ToString();
            balanceTb.Text = AccountList.SelectedRows[0].Cells[2].Value.ToString();
            AccNameTb.Text = AccountList.SelectedRows[0].Cells[3].Value.ToString();
            PhoneTb.Text = AccountList.SelectedRows[0].Cells[4].Value.ToString();
            SecretTb.Text = AccountList.SelectedRows[0].Cells[5].Value.ToString();
            AddTb.Text = AccountList.SelectedRows[0].Cells[6].Value.ToString();
            if (AccNumTb.Text == "")
            {
                Key = "";
            }
            else
            {
                Key = AccountList.SelectedRows[0].Cells[0].Value.ToString();
            }


        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (AccNameTb.Text == "" || AccNumTb.Text == "" || AddTb.Text == "" || balanceTb.Text == "" || PhoneTb.Text == "" || SecretTb.Text == "")
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string AcNumber = AccNumTb.Text;
                    string AcName = AccNameTb.Text;
                    string Phone = PhoneTb.Text;
                    string Secret = SecretTb.Text;
                    string Address = AddTb.Text;
                    int Balance = Convert.ToInt32(balanceTb.Text);
                    string Query = "insert into AccountTbl values('{0}','{1}','{2}','{3}','{4}','{5}','{6}')";
                    Query = string.Format(Query, AcNumber, DateTime.Today.Date.ToString(), Balance, AcName, Phone, Secret, Address);
                    //Query = string.Format(Query, AcNumber, AcName, Phone, Secret, Address);
                    Con.SetData(Query);
                    MessageBox.Show("Account created!!!");
                    ShowAccounts();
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
            AccNameTb.Text = "";
            AccNameTb.Text = "";
            PhoneTb.Text = "";
            SecretTb.Text = "";
            AddTb.Text = "";
            balanceTb.Text = "";

            if (AccNumTb.Text == "")
            {
                Key = "";
            }
            else
            {
                Key = AccountList.SelectedRows[0].Cells[1].Value.ToString();
            }
        }
        private void EditBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string AcNumber = AccNumTb.Text;
                string AcName = AccNameTb.Text;
                string Phone = PhoneTb.Text;
                string Secret = SecretTb.Text;
                string Address = AddTb.Text;
                int Balance = Convert.ToInt32(balanceTb.Text);
                string Query = "update AccountTbl set Balance='{0}',AcName='{1}',AcPhone='{2}',SecretCode='{3}',AccAddress='{4}' where AcNumber='{5}'";
                Query = string.Format(Query, Balance, AcName, Phone, Secret, Address, Key);
                Con.SetData(Query);
                MessageBox.Show("Accout Updated!!!");
                ShowAccounts();
                ClearFields();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {

            if (AccNameTb.Text == "" || AccNumTb.Text == "" || AddTb.Text == "" || balanceTb.Text == "" || PhoneTb.Text == "" || SecretTb.Text == "")
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string AcNumber = AccNumTb.Text;


                    string Query = "Delete from AccountTbl where AcNumber='{0}'";
                    Query = string.Format(Query, AcNumber);
                    Con.SetData(Query);
                    MessageBox.Show("Account Deleted!!!");
                    ShowAccounts();
                    ClearFields();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);

                }
            }
        }

        private void AccNumTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void AcDashBtn_Click(object sender, EventArgs e)
        {
            Dashboard Obj = new Dashboard();
            Obj.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void MyTransBtn_Click(object sender, EventArgs e)
        {
            Users Obj = new Users();
            Obj.Show();
            this.Hide();
        }

        private void MyAcBtn_Click(object sender, EventArgs e)
        {
            Accounts Obj = new Accounts();
            Obj.Show();
            this.Hide();
        }

        private void AcLogBtn_Click(object sender, EventArgs e)
        {
            Login Obj = new Login();
            Obj.Show();
            this.Hide();
        }
    }
}
