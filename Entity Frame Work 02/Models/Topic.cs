using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Frame_Work_02.Models
{
    internal class Topic
    {
        #region Table

        public int ID { get; set; }
        public string Name { get; set; } = null!;
        #endregion
        #region Realtionship Topic And Course
        public List<Course> Courses { get; set; }
        #endregion
    }
}
