using SkyTouchApi.Models;
using System.Data;

namespace SkyTouchApi.Interfaces
{
    public interface ISectionRepository
    {
        public DataTable AddSection(Section obj);
        List<Section> GetSection(int id_acadmicyear);
    }
}
