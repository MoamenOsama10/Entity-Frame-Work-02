using Entity_Frame_Work_02.Models;

namespace Entity_Frame_Work_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Main Models
            using Main db = new Main();
            #region Insert-Create

            //  var  Student=new Student()
            //{
            //      FName = "Ahmed",
            //      LName = "Ali",
            //      Address = "Cairo",
            //      Age = 22,
            //      Dep_Id = 1
            //};

            // Console.WriteLine(db.Entry(Student).State);

            //    db.Students.Add(Student);

            // Console.WriteLine(db.Entry(Student).State);
            // db.SaveChanges();
            #endregion
            #region Read
            //var Result = db.Students;
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Update

          //  var Result2 = db.Students.FirstOrDefault(s => s.Id == 1);
          //Result2.FName = "Mohamed";
          //  db.Update(Result2);
          //  db.SaveChanges();
            #endregion
            #region Delete
      //var Delete= db.Students.FirstOrDefault(S => S.Id == 4);
      //      db.Remove(Delete);
      //      db.SaveChanges();

            #endregion
            #endregion


        }
    }
}
