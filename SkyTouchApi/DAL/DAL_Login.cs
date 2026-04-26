using SkyTouchApi.Interfaces;
using SkyTouchApi.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SkyTouchApi.DAL
{
    public class DAL_Login: ILoginRepository
    {

        private readonly DbHelper _dbHelper;
        public DAL_Login(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }
        public DataTable GetloginDetails()
        {
             DataTable dt = new DataTable();
            return dt;
        }

        public User GetUserByUsername(string username)
        {
            SqlParameter[] parameters = { new SqlParameter("@Username", username) };
            DataTable dt = _dbHelper.ExecuteStoredProcedure("sp_GetUserByUsername", parameters);
            if (dt.Rows.Count == 0)
                return null;

            return new User
            {
                UserId = Convert.ToInt32(dt.Rows[0]["id"]),
                Username = dt.Rows[0]["Username"].ToString(),
                PasswordHash = dt.Rows[0]["PasswordHash"].ToString()
            };
        }
        public int  AddUser(User user)
        {
            SqlParameter[] parameters =
            { new SqlParameter("@FullName", user.FullName)                  
             ,new SqlParameter("@Username", user.Username)
            ,new SqlParameter("@email", user.Email)
            ,new SqlParameter("@PasswordHash", user.PasswordHash)
            ,new SqlParameter("@id_role", user.IdRole)        
            ,new SqlParameter("@IsActive", user.IsActive)        
            };
                        

        int rowsAffected = _dbHelper.ExecuteScalarInt("AddUser", parameters);

            return rowsAffected;
        }
    }
}
