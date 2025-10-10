using Microsoft.AspNetCore.Mvc;
using SkyTouchApi.Models;
using System.Data;

namespace SkyTouchApi.Interfaces
{
    public interface IMenuRepository
    {

        public DataTable GetMenuList();

        public DataTable GetMenu(menu obj);
        public DataTable GetParentMenu(menu obj);
      //  int AddMenu(menu obj);

        
        public DataTable AddMenu(menu obj);
        public int DeleteMenu(int id_menu);
    }
}
