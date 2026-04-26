using SkyTouchApi.Models;
using System.Data;

namespace SkyTouchApi.Interfaces
{
    public interface IAcademicYearRepository
    {
       // DataTable GetAcadmicYear();
        List<AcademicYear> GetAcademicYear();
        int AddAcadmicYear(AcademicYear obj);
    }
}
