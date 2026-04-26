using System.Data;
using Microsoft.Data.SqlClient;

namespace SkyTouchApi.Models
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SchoolDbConnection");
        }

        
        public DataTable ExecuteStoredProcedure1(string procName, SqlParameter[] parameters)
        {


            DataTable dt = new DataTable();
          
            return dt;

        }
        public DataTable ExecuteStoredProcedure(string procName, SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        public object ExecuteScalar(string procName, SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(procName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar(); // returns first column of first row
            }
        }
        public int ExecuteScalarInt(string procName, SqlParameter[] parameters)
        {
            object result = ExecuteScalar(procName, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public string ExecuteScalarString(string procName, SqlParameter[] parameters)
        {
            object result = ExecuteScalar(procName, parameters);
            return result?.ToString();
        }

        public bool ExecuteScalarBool(string procName, SqlParameter[] parameters)
        {
            object result = ExecuteScalar(procName, parameters);
            return result != null && Convert.ToBoolean(result);
        }
    }
}
