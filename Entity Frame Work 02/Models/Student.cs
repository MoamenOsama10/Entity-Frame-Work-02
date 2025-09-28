using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Frame_Work_02.Models
{
    internal class Student
    {
        #region Columns
        [Key]  public int Id { get; set; }
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public string Address { get; set; }= null!;
        public int Age { get; set; }

        #endregion
        #region RealtionShip
        public int DepartmentID { get; set; }
        public Department Department { get; set; } = null!;

        public List<Course> Course { get; set; } 
        #endregion
    }
}
