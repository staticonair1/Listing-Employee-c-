using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace empno // توجه: نام نیم‌اسپیس پروژه خود را اینجا چک کنید
{
    // کلاس کارمند با قابلیت مقایسه برای سورت کردن
    public class Employee : IComparable<Employee>
    {
        // ویژگی‌ها (Properties)
        public string Name { get; set; }
        public string SecondName { get; set; }
        public string Number { get; set; }
        public decimal Salary { get; set; }

        // کانستراکتور برای ساخت راحت شیء
        public Employee(string name, string secondName, string number, decimal salary)
        {
            Name = name;
            SecondName = secondName;
            Number = number;
            Salary = salary;
        }

        // متد برای نمایش اطلاعات در لیست باکس به صورت مرتب
        public override string ToString()
        {
            return $"{Name} {SecondName} | شماره: {Number} | حقوق: {Salary:N0}";
        }

        // متد مقایسه برای سورت کردن بر اساس حقوق
        public int CompareTo(Employee other)
        {
            // برای سورت صعودی (کم به زیاد)
            return this.Salary.CompareTo(other.Salary);

            // اگر سورت نزولی (زیاد به کم) خواستید، از این استفاده کنید:
            // return other.Salary.CompareTo(this.Salary);
        }
    }
}

