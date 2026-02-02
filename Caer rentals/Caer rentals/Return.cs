using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Caer_rentals
{
    public partial class Return : Form
    {
        public Return()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void CarRegCb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    
         SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\Robin\Documents\CarRentalManagementdb.mdf;Integrated Security=True;Connect Timeout=30");
         private void populate()
         {
             Con.Open();
             string query = "select * from RentalTbl";
             SqlDataAdapter da = new SqlDataAdapter(query, Con);
             SqlCommandBuilder builder = new SqlCommandBuilder(da);
             var ds = new DataSet();
             da.Fill(ds);
             RentDGV.DataSource = ds.Tables[0];
             Con.Close();
         }
         private void populateRet()
         {
             Con.Open();
             string query = "select * from ReturnTbl";
             SqlDataAdapter da = new SqlDataAdapter(query, Con);
             SqlCommandBuilder builder = new SqlCommandBuilder(da);
             var ds = new DataSet();
             da.Fill(ds);
             ReturnDGV.DataSource = ds.Tables[0];
             Con.Close();
         }
         private void Deleteonreturn()
         {

             int rentId;
             rentId =Convert.ToInt32(RentDGV.SelectedRows[0].Cells[0].Value.ToString());

             Con.Open();
             string query = "delete from RentalTbl where RentId=" + rentId + ";";
             SqlCommand cmd = new SqlCommand(query, Con);
             cmd.ExecuteNonQuery();
           //  MessageBox.Show("Rental Deleted Successfully");
             Con.Close();
          // UpdateonRentDelete();
             populate();

         }
        private void Return_Load(object sender, EventArgs e)
        {
            populate();
            populateRet();
        }

        private void RentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            DataGridViewRow row = RentDGV.Rows[i];
            CarIdTb.Text = row.Cells[1].Value.ToString();
            CustNameTb.Text = row.Cells[2].Value.ToString();
            ReturnDate.Text = row.Cells[4].Value.ToString();
            DateTime d1 = ReturnDate.Value.Date;
            DateTime d2 = DateTime.Now;
            TimeSpan t = d2 - d1;
            int NrOfDays = Convert.ToInt32(t.TotalDays);
            if (NrOfDays <= 0) 
            {
                DelayTb.Text = "No Delay";
                FineTb.Text = "0";
            }else
            {
                DelayTb.Text ="" + NrOfDays;
                FineTb.Text= ""+(NrOfDays * 100);
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void button1_Click(object sender, EventArgs e)
       
        {
            if (IdTb.Text == "" || CustNameTb.Text == "" || FineTb.Text == "" || DelayTb.Text=="" || DelayTb.Text=="")
            {
                MessageBox.Show("Missing information");
            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "insert into ReturnTbl values(" + IdTb.Text + ",'" + CarIdTb.Text + "','" + CustNameTb.Text + "', '"+ ReturnDate.Text +"','" + DelayTb.Text + "','" + FineTb.Text + "')";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    //cmd.ExecuteNonQuery();
                    MessageBox.Show("Car Dully Returned");
                    Con.Close();
                    //UpdateonRent();
                    populateRet();
                    Deleteonreturn();
                    
                    

                }
                catch (Exception Myex)
                {
                    MessageBox.Show(Myex.Message);
                }



            }
        }

        private void ReturnGDV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ReturnDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
