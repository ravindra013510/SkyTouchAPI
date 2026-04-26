using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Data;
using Microsoft.Data.SqlClient;
namespace SkyTouchApi.DAL
{

    public class DAL_Menu: IMenuRepository
    {
        private readonly DbHelper _dbHelper;
        public DAL_Menu(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public DataTable GetMenuList()
        {
            SqlParameter[] parameters = new SqlParameter[]
            {

            };
            var dt = _dbHelper.ExecuteStoredProcedure("menulist", parameters);         
             return dt;
        }

        public DataTable GetMenu(menu obj)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                //new SqlParameter("@Id_role", obj.Id_role)
            };
            var dt = _dbHelper.ExecuteStoredProcedure("sp_GetMenu_test", parameters);
            return dt;
        }
        public DataTable GetParentMenu(menu obj)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {

            };
            var dt = _dbHelper.ExecuteStoredProcedure("get_parentmenu", parameters);
            return dt;
        }
        public DataTable AddMenu(menu obj)
        {
            SqlParameter[] parameters = new SqlParameter[]
           {
               new SqlParameter("@id_menu", obj.id_menu),
               new SqlParameter("@menu_name", obj.menu_name),
               new SqlParameter("@display_name", obj.display_name),
               new SqlParameter("@id_parent", obj.Id_parent_menu)
           };
            var dt = _dbHelper.ExecuteStoredProcedure("add_menu", parameters);
            return dt;
        }

        public int DeleteMenu(int id_menu)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id_menu", id_menu),

                new SqlParameter("@result", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                }
            };

            _dbHelper.ExecuteStoredProcedure("sp_delete_menu", parameters);

            int result = (int)parameters[1].Value; // <-- get output here

            return result;
        }
    }
}
