using System;
using System.Data;
using System.Windows.Forms;

namespace BankApp
{
    public partial class Dashboard : Form
    {
        // Veritabaný iþlemlerini yapmak için Functions sýnýfýný kullanýyorum
        Functions Con;

        // Kullanýcýnýn mevcut bakiyesini burada tutuyorum
        int Balance;

        // Giriþ yapan kullanýcýnýn hesap bilgilerini saklýyorum
        string SAccountNumber = "";
        string SAccountName = "";

        public Dashboard()
        {
            InitializeComponent();

            // Veritabaný baðlantý nesnesini baþlatýyorum
            Con = new Functions();

            // Login formundan gelen deðerleri güvenli þekilde alýyorum
            Balance = Login.Balance != null ? Convert.ToInt32(Login.Balance) : 0;
            SAccountName = Login.AcName ?? "";
            SAccountNumber = Login.AcNumber ?? "";

            // Bakiyeyi label üzerinde gösteriyorum
            AmountLbl.Text = "Rs " + Balance;

            // Hesap numarasýný güvenlik için maskeli gösteriyorum (son 4 hane görünüyor)
            if (SAccountNumber.Length >= 4)
                AcNumberLbl.Text = "**** **** **** " + SAccountNumber.Substring(SAccountNumber.Length - 4);
            else
                AcNumberLbl.Text = SAccountNumber;

            // Sayfa açýlýr açýlmaz hesaplarý ve iþlemleri yüklüyorum
            GetAccounts();
            ShowTransactions();
        }

        private void GetAccounts()
        {
            try
            {
                // ComboBox içine hesap numarasý ve isimleri dolduruyorum
                string Query = "select AcNumber, AcName from AccountTbl";
                DataTable dt = Con.GetData(Query);

                AccountCb.DataSource = dt;
                AccountCb.ValueMember = "AcNumber";
                AccountCb.DisplayMember = "AcName";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ShowTransactions()
        {
            try
            {
                // Yapýlan para transferlerini tabloya getiriyorum
                string Query = @"select ReceiverName as Receiver,
                                Amount as [Money Sent],
                                TrType as [Operation],
                                TrDate as [Date],
                                Message
                                from TransactionTbl";

                TransactionsTbl.DataSource = Con.GetData(Query);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearFields()
        {
            // Transfer sonrasý textboxlarý temizliyorum
            MessageTb.Text = "";
            AmountTb.Text = "";
        }

        private void UpdateBalanceSender(int newBalance)
        {
            try
            {
                // Gönderen hesabýn bakiyesini güncelliyorum
                string Query = $"Update AccountTbl set Balance={newBalance} where AcNumber='{SAccountNumber}'";
                Con.SetData(Query);

                // Form içindeki bakiyeyi de güncel tutuyorum
                Balance = newBalance;
                AmountLbl.Text = "Rs " + Balance;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateBalanceReceiver(int amount)
        {
            try
            {
                // Seçili alýcý hesabý alýyorum
                if (AccountCb.SelectedValue == null) return;

                string receiverAcNumber = AccountCb.SelectedValue.ToString();

                // Alýcýnýn mevcut bakiyesini çekiyorum
                string selectQuery = $"SELECT Balance FROM AccountTbl WHERE AcNumber='{receiverAcNumber}'";
                DataTable dt = Con.GetData(selectQuery);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Receiver account not found!");
                    return;
                }

                decimal current = Convert.ToDecimal(dt.Rows[0]["Balance"]);

                // Gönderilen miktarý ekleyerek yeni bakiyeyi hesaplýyorum
                decimal newBal = current + amount;

                // Alýcý bakiyesini güncelliyorum
                string updateQuery = $"UPDATE AccountTbl SET Balance={newBal} WHERE AcNumber='{receiverAcNumber}'";
                Con.SetData(updateQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        int NBalance;

        private void TransferBtn_Click(object sender, EventArgs e)
        {
            // Alanlar boþ mu kontrol ediyorum
            if (AmountTb.Text == "" || MessageTb.Text == "" || AccountCb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Data!");
                return;
            }

            try
            {
                // Girilen miktarý sayýya çeviriyorum
                int Amount = Convert.ToInt32(AmountTb.Text);

                // Bakiye yeterli mi kontrol ediyorum
                if (Amount > Balance)
                {
                    MessageBox.Show("Insufficient balance!");
                    return;
                }

                // Transfer bilgilerini hazýrlýyorum
                string SenderNumber = SAccountNumber;
                string SenderName = SAccountName;
                string Message = MessageTb.Text;
                string TType = "Transfer";
                string RName = AccountCb.Text;
                string RNumber = AccountCb.SelectedValue.ToString();

                // Yeni gönderici bakiyesini hesaplýyorum
                NBalance = Balance - Amount;

                // Ýþlem kaydýný transaction tablosuna ekliyorum
                string Query = $"insert into TransactionTbl values(" +
                               $"'{SenderNumber}','{SenderName}','{RNumber}','{RName}'," +
                               $"{Amount},{Balance},'{TType}','{DateTime.Now}','{Message}')";

                Con.SetData(Query);

                // Bakiyeleri güncelliyorum
                UpdateBalanceSender(NBalance);
                UpdateBalanceReceiver(Amount);

                MessageBox.Show("Money Sent!");

                // Alanlarý temizleyip tabloyu yeniliyorum
                ClearFields();
                ShowTransactions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GetBalance()
        {
            try
            {
                // ComboBox'tan seçilen hesabýn bakiyesini çekiyorum
                if (AccountCb.SelectedValue == null) return;

                string acc = AccountCb.SelectedValue.ToString();
                string query = $"SELECT Balance FROM AccountTbl WHERE AcNumber='{acc}'";

                DataTable dt = Con.GetData(query);

                if (dt.Rows.Count > 0)
                {
                    decimal bal = Convert.ToDecimal(dt.Rows[0]["Balance"]);
                    // Ýstersem burada ekrana da yazdýrabilirim
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AccountCb_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Hesap seçimi deðiþince bakiyeyi tekrar kontrol ediyorum
            GetBalance();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            // Çýkýþ yap butonu — login ekranýna geri dönüyorum
            Login Obj = new Login();
            Obj.Show();
            this.Hide();
        }

        private void DashBtn_Click(object sender, EventArgs e)
        {

            Dashboard Obj = new Dashboard();
            Obj.Show();
            this.Hide();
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
    }
}
