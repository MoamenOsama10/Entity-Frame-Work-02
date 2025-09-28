using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Frame_Work_02.Models
{
    internal class Department
    {
        #region Table

        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public int HiringDate { get; set; }
        #endregion
        #region RealtionShip
        public List<Student> Students { get; set; } = null!;
        /***/
        public List<Instructor> Instructors { get; set; } = null!;
        /***/
        [InverseProperty("InstructorID")]
        public int InstructorID { get; set; }
        public  Instructor Instructor { get; set; }
        /***/

        #endregion
    }
}
