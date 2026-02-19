using BankApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BankApp
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            Con = new Functions();
        }
        Functions Con;
        public static string AcName;
        public static string AcNumber;
        public static int Balance;

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (RoleCb.SelectedIndex == -1 || UnameTb.Text == "" || PasswordTb.Text == "")
            {
                MessageLbl.Text = "Missing info!!!";
            }
            else if (RoleCb.SelectedIndex == 0)
            {
                string Query = "select UId,UName,UPassword from UsersTbl where UName='{0}' and UPassword='{1}'";
                Query = string.Format(Query, UnameTb.Text, PasswordTb.Text);
                DataTable dt = Con.GetData(Query);
                if (dt.Rows.Count == 0)
                {
                    MessageLbl.Text = "Invalid User";
                }
                else
                {
                    Accounts Obj = new Accounts();
                    Obj.Show();
                    this.Hide();
                }
            }
            else
            {
                string Query = "select AcNumber,Balance,SecretCode from AccountTbl where AcName='{0}' and SecretCode='{1}'";
                Query = string.Format(Query, UnameTb.Text, PasswordTb.Text);
                DataTable dt = Con.GetData(Query);
                if (dt.Rows.Count == 0)
                {
                    MessageLbl.Text = "Invalid User";
                }
                else
                {
                    AcName = dt.Rows[0][2].ToString();
                    AcNumber = dt.Rows[0][0].ToString();
                    Balance = Convert.ToInt32(dt.Rows[0][1].ToString());
                    Dashboard Obj = new Dashboard();
                    Obj.Show();
                    this.Hide();
                }
            }
        }

    }
}

