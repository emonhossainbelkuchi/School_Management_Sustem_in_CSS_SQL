using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System_Design
{
    public partial class Student : Form
    {
        public Student()
        {
            InitializeComponent();
            con = new Functions();
            ShowStudent();
        }

        Functions con;
        private void ShowStudent()
        {
            string Query = "Select * from StudentTbl";
            StudentDGV.DataSource = con.GetData(Query);

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        int key;
        private void StudentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SFNameTb.Text = StudentDGV.SelectedRows[0].Cells[1].Value.ToString();
            SLNameTb.Text = StudentDGV.SelectedRows[0].Cells[2].Value.ToString();
            BDateTb.Text = StudentDGV.SelectedRows[0].Cells[3].Value.ToString();
            GenCTb.Text = StudentDGV.SelectedRows[0].Cells[4].Value.ToString();
            PhoneTb.Text = StudentDGV.SelectedRows[0].Cells[5].Value.ToString();
            AddressTb.Text = StudentDGV.SelectedRows[0].Cells[6].Value.ToString();
            if (SFNameTb.Text == " ")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(StudentDGV.SelectedRows[0].Cells[1].Value.ToString());
            }
        }
        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (SFNameTb.Text == "" || SLNameTb.Text == "" || PhoneTb.Text == "" || AddressTb.Text == "")
            {
                MessageBox.Show("Missing Data!!! ");
            }
            else
            {
                try
                {
                    string StdFName = SFNameTb.Text;
                    string StdLName = SLNameTb.Text;
                    string BirthDate = BDateTb.Value.ToString("yyyy-MM-dd");
                    string Gender = GenCTb.SelectedItem.ToString();
                    string Phone = PhoneTb.Text;
                    string Address = AddressTb.Text;
                    string Query = "Insert Into StudentTbl values ('{0}','{1}','{2}','{3}','{4}','{5}')";
                    Query = string.Format(Query, StdFName, StdLName, BirthDate, Gender, Phone, Address);
                    con.SetData(Query);
                    MessageBox.Show("Student Added Successfully!!!");
                    ShowStudent();
                    SFNameTb.Text = "";
                    SLNameTb.Text = "";
                    PhoneTb.Text = "";
                    AddressTb.Text = "";
                    BDateTb.Text = "";
                    GenCTb.Text = "";

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (SFNameTb.Text == "" || SLNameTb.Text == "" || PhoneTb.Text == "" || AddressTb.Text == "")
            {
                MessageBox.Show("Missing Data!!! ");
            }
            else
            {
                try
                {
                    string StdFName = SFNameTb.Text;
                    string StdLName = SLNameTb.Text;
                    string BirthDate = BDateTb.Value.ToString("yyyy-MM-dd");
                    string Gender = GenCTb.SelectedItem.ToString();
                    string Phone = PhoneTb.Text;
                    string Address = AddressTb.Text;
                    string Query = "Update StudentTbl set StdFName = '{0}',StdLName = '{1}',BirthDate = '{2}',Gender = '{3}',Phone = '{4}',Address = '{5}' where StdId = {6}";
                    Query = string.Format(Query, StdFName, StdLName, BirthDate, Gender, Phone, Address, key);
                    con.SetData(Query);
                    MessageBox.Show("Student Update Successfully!!!");
                    ShowStudent();
                    SFNameTb.Text = "";
                    SLNameTb.Text = "";
                    PhoneTb.Text = "";
                    AddressTb.Text = "";
                    BDateTb.Text = "";
                    GenCTb.Text = "";

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        private void ResetBtn_Click(object sender, EventArgs e)
        {
            SFNameTb.Text = "";
            SLNameTb.Text = "";
            PhoneTb.Text = "";
            AddressTb.Text = "";
            BDateTb.Text = "";
            GenCTb.Text = "";
        }
        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (SFNameTb.Text == "" || SLNameTb.Text == "" || PhoneTb.Text == "" || AddressTb.Text == "")
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string StdFName = SFNameTb.Text;
                    string StdLName = SLNameTb.Text;
                    string BirthDate = BDateTb.Value.ToString("yyyy-MM-dd");
                    string Gender = GenCTb.SelectedItem.ToString();
                    string Phone = PhoneTb.Text;
                    string Address = AddressTb.Text;
                    string Query = "Delete from StudentTbl where StdId ={0}";
                    Query = string.Format(Query, key);
                    con.SetData(Query);
                    MessageBox.Show("Student Delete Successfully!!!");
                    ShowStudent();
                    SFNameTb.Text = "";
                    SLNameTb.Text = "";
                    PhoneTb.Text = "";
                    AddressTb.Text = "";
                    BDateTb.Text = "";
                    GenCTb.Text = "";


                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        private void CoursesLbl_Click(object sender, EventArgs e)
        {
            Courses obj = new Courses();
            obj.Show();
            this.Hide();
        }
        private void SMarks_Click(object sender, EventArgs e)
        {
            Marks obj = new Marks();
            obj.Show();
            this.Hide();
        }
        private void SLogoutBtn_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }
    }
}

