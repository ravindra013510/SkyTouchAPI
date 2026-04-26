
using Microsoft.AspNetCore.Mvc;
using SkyTouchApi.Models;
using System.Data;
namespace SkyTouchApi.Interfaces
{
    public interface ILoginRepository
    {
         public DataTable GetloginDetails();
        User GetUserByUsername(string username);
        public int AddUser(User request);

    }
}
