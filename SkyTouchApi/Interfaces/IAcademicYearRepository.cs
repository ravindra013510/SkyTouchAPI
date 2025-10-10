using SkyTouchApi.Models;
using System.Data;

namespace SkyTouchApi.Interfaces
{
    public interface IAcademicYearRepository
    {
        DataTable GetAcadmicYear();
        int AddAcadmicYear(AcademicYear obj);
    }
}
