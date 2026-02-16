using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_Management_System_Design
{
    public partial class Marks : Form
    {
        public Marks()
        {
            InitializeComponent();
            con = new Functions();
            GetSubject();
            GetStudent();
            ShowMarks();
        }
        Functions con;
        private void GetSubject()
        {
            string Query = "Select * from CourseTbl ";
            SubjectCb.ValueMember = con.GetData(Query).Columns["CourseId"].ToString();
            SubjectCb.DisplayMember = con.GetData(Query).Columns["CourseName"].ToString();
            SubjectCb.DataSource = con.GetData(Query);
        }
        private void ShowMarks()
        {
            string Query = "Select * from MarksTbl";
            MarksDGV.DataSource = con.GetData(Query);
        }

        private void GetStudent()
        {
            string Query = "Select * from StudentTbl ";
            StudCb.ValueMember = con.GetData(Query).Columns["StdId"].ToString();
            //StudCb.DisplayMember = con.GetData(Query).Columns["StdFName"].ToString();
            //DataTable dt = con.GetData(Query);
            //if (dt != null && dt.Columns.Contains("StdFName"))
            //{
            //    StudCb.DisplayMember = dt.Columns["StdFName"].ColumnName;
            //}
            //else
            //{
            //    MessageBox.Show("Column not found or Data is null!");
            //}
            StudCb.DataSource = con.GetData(Query);

        }

        private void MCourseLbl_Click(object sender, EventArgs e)
        {
            Courses obj = new Courses();
            obj.Show();
            this.Hide();
        }
        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (RemarksTb.Text == "" || ScoreTb.Text == "" )
            {
                MessageBox.Show("Missing Data!!! ");
            }
            else
            {
                try
                {
                    string Remarks = RemarksTb.Text;
                    string Score = ScoreTb.Text;
                    int Student = Convert.ToInt32(StudCb.SelectedValue.ToString()); 
                    int Subject = Convert.ToInt32(SubjectCb.SelectedValue.ToString()); 
                    string Query = "Insert Into MarksTbl values ({0},{1},'{2}','{3}')";
                    Query = string.Format(Query, Student, Subject, Score, Remarks );
                    con.SetData(Query);
                    MessageBox.Show("Marks Add successfully!!!");
                    ShowMarks();
                    RemarksTb.Text = "";
                    ScoreTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        private void MResetBtn_Click(object sender, EventArgs e)
        {
            RemarksTb.Text = "";
            ScoreTb.Text = "";
        }
        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }
        private void StudentLbl_Click(object sender, EventArgs e)
        {
            Student obj = new Student();
            obj.Show();
            this.Hide();
        }
        private void MMaarksLbl_Click(object sender, EventArgs e)
        {
            Marks obj = new Marks();
            obj.Show();
            this.Hide();
        }
        int key;
        private void MarksDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            RemarksTb.Text = MarksDGV.SelectedRows[0].Cells[1].Value.ToString();
            ScoreTb.Text = MarksDGV.SelectedRows[0].Cells[2].Value.ToString();
            if (RemarksTb.Text == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(MarksDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (RemarksTb.Text == "" || ScoreTb.Text == "")
            {
                MessageBox.Show("Missing Data!!! ");
            }
            else
            {
                try
                {
                    string Remarks = RemarksTb.Text;
                    string Score = ScoreTb.Text;
                    int Student = Convert.ToInt32(StudCb.SelectedValue.ToString());
                    int Subject = Convert.ToInt32(SubjectCb.SelectedValue.ToString());
                    string Query = "Update  MarksTbl set Remarks = '{0}',Score ='{1}',StdId = '{2}', Subject = '{3}' where MId ={4} ";
                    Query = string.Format(Query, Student, Subject, Score, Remarks , key );
                    con.SetData(Query);
                    MessageBox.Show("Marks Update successfully!!!");
                    ShowMarks();
                    RemarksTb.Text = "";
                    ScoreTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (RemarksTb.Text == "" || ScoreTb.Text == "")
            {
                MessageBox.Show("Missing Data!!! ");
            }
            else
            {
                try
                {
                    string Remarks = RemarksTb.Text;
                    string Score = ScoreTb.Text;
                    int Student = Convert.ToInt32(StudCb.SelectedValue.ToString());
                    int Subject = Convert.ToInt32(SubjectCb.SelectedValue.ToString());
                    string Query = "Delete from  MarksTbl where MId ={0} ";
                    Query = string.Format(Query, key);
                    con.SetData(Query);
                    MessageBox.Show("Marks Delete succefully!!!");
                    ShowMarks();
                    RemarksTb.Text = "";
                    ScoreTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }

        }
    }
}
