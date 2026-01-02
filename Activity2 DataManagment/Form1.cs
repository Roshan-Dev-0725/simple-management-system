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

namespace Activity2_DataManagment
{
    public partial class Form1 : Form
    {
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
        }
        private List<Student> students = new List<Student>();
        public Form1()
        {
            InitializeComponent();
            RefreshList();
        }
        private void RefreshList()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = students;
        }
        public void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dataGridView1.ClearSelection();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(int.TryParse(textBox1.Text,out int id) && int.TryParse(textBox3.Text,out int age))
            {
                students.Add(new Student { Id = id, Name = textBox2.Text, Age = age });
                RefreshList();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Enter valid id and Age");
            }
            
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(int.TryParse(textBox1.Text,out int id))
            {
                var student = students.Find(s=>s.Id == id);
                if(student != null)
                {
                    student.Name = textBox2.Text;
                    student.Age=int.Parse(textBox3.Text);

                    Refresh();
                    ClearInputs();

                }
                else
                {
                    MessageBox.Show("Student Not Found");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(int.TryParse(textBox1.Text,out int id ))
            {
                var student = students.Find(s => s.Id == id);
                if(student != null)
                {
                    students.Remove(student);
                    RefreshList();
                    ClearInputs() ;
                }
                else
                {
                    MessageBox.Show("Student Not Found");
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int id))
            {
                var result = students.FindAll(s => s.Id == id);
                dataGridView1.DataSource = result;
                
            }
            else
            {
                MessageBox.Show("Invalid id ");
            }
        }
    }
}
