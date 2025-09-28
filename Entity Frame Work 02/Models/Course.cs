using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Frame_Work_02.Models
{
    internal class Course
    {
        #region Table

[Key]   public int ID { get; set; }
        public double Duration { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; }= null!;
        #endregion
        #region ReationShip Course And Topic
        public int TopicID { get; set; }
        public Topic Topic { get; set; } = null;

        public List<Student> Student { get; set; }
        /***/
        public List<Instructor> Instructors { get; set; }
        #endregion
    }
}
