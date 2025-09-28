using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Frame_Work_02.Models
{
    internal class Instructor
    {
        #region Table
        public int ID { get; set; }
        public string Name { get; set; }= null!;
        public string Adress { get; set; } = null!;
        public double Salary { get; set; }
        public int HourRate { get; set; }
        public double Bouns { get; set; }
        #endregion
        #region Realtionship One
        [InverseProperty("DepartmentID")]
        public int DepartmentID { get; set;}
        public Department Department { get; set; }
        /***/
        public List<Department> Departments { get; set;}
        /***/
        public List<Course> Courses { get; set; }

        #endregion
    }
}
