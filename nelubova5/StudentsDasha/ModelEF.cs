using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace nelubova5.StudentsDasha
{
    public partial class ModelEF : DbContext
    {
        public ModelEF()
            :base("ModelEF1")
        {
        }

        public virtual DbSet<Student> Student { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
