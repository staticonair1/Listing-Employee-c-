using System.ComponentModel; // لازم برای BindingList
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace empno // نام نیم‌اسپیس پروژه شما
{
    // کلاس Employee باید در فایل Employee.cs و یا اینجا خارج از کلاس Form1 تعریف شده باشد
    /*
    public class Employee 
    {
        public string Name { get; set; }
        //... بقیه پراپرتی‌ها
    }
    */

    public partial class Form1 : Form
    {
        // استفاده از BindingList برای اتصال بهتر به GridView
        private List<Employee> employeeList = new List<Employee>();
        private BindingSource employeeBindingSource = new BindingSource();

        public Form1()
        {
            InitializeComponent();

            // 1. تنظیم اتصال داده‌ها
            employeeBindingSource.DataSource = employeeList;
            dataGridView1.DataSource = employeeBindingSource;

            // 2. تنظیم نام فارسی ستون‌ها
            // این تنظیمات باید بعد از اتصال DataSource انجام شود
            dataGridView1.AutoGenerateColumns = true;
            if (dataGridView1.Columns.Contains("Name"))
            {
                dataGridView1.Columns["Name"].HeaderText = "نام";
                dataGridView1.Columns["SecondName"].HeaderText = "نام خانوادگی";
                dataGridView1.Columns["Number"].HeaderText = "شماره تماس/ID";
                dataGridView1.Columns["Salary"].HeaderText = "حقوق (تومان)";
            }
        }

        // متد Form1_Load کاملاً خالی و بدون استفاده است.
        private void Form1_Load(object sender, EventArgs e)
        {
            // این متد برای این پروژه نیازی به کد ندارد.
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // ... (بخش اعتبارسنجی و ساخت شیء newEmp) ...
                if (string.IsNullOrWhiteSpace(textBox1.Text) || !decimal.TryParse(textBox4.Text, out decimal salary))
                {
                    MessageBox.Show("لطفا نام و حقوق معتبر وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Employee newEmp = new Employee(
                    textBox1.Text,
                    textBox2.Text,
                    textBox3.Text,
                    salary
                );

                // 2. اضافه کردن به لیست. 
                employeeList.Add(newEmp);

                // **********************************************
                // 3. سورت کردن لیست و رفرش BindingSource (تغییر اصلی)
                employeeList.Sort(); // حالا این کار می‌کند چون IComparable را اضافه کردیم

                // این دو خط، DataGridView را مجبور به تازه‌سازی و نمایش سورت جدید می‌کند
                employeeBindingSource.ResetBindings(false);
                // **********************************************

                // 4. خالی کردن ورودی‌ها
                ClearInputs();
                textBox1.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطایی هنگام افزودن کارمند رخ داد: " + ex.Message, "خطای برنامه", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // تابع کمکی برای خالی کردن ورودی‌ها
        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        // متدهای UpdateListBox، employeeList.Sort() و کد تکراری حذف شدند.
    }
}