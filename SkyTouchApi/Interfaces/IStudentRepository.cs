using SkyTouchApi.Models;
using System.Data;

namespace SkyTouchApi.Interfaces
{
    public interface IStudentRepository
    {
        public DataTable AddStudent(Student obj);
        List<Student> GetStudentList();
    }
}
