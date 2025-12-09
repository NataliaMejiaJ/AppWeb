using Microsoft.Data.SqlClient;
using System.Data;

namespace AppWeb1.lib
{
    public class DbManager : IDbManager
    {
        //Insercion, modificacion, eliminacion de datos y tambien se podria alter, create y drop
        public int ExecuteNonQuery(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                using (SqlCommand query = conn.CreateCommand())
                {

                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;
                    if (parameters != null)
                    {
                        query.Parameters.AddRange(parameters.ToArray());
                    }
                    
                    int rowsAffected = query.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
        }

        public object ExecuteScalar(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                using (SqlCommand query = conn.CreateCommand())
                {
                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;
                    if (parameters != null)
                    {
                        query.Parameters.AddRange(parameters.ToArray());
                    }
                    object result = query.ExecuteScalar();
                    return result;
                }
            }
        }

        public void ExecuteQuery(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters, Action<SqlDataReader> readAction)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                using (SqlCommand query = conn.CreateCommand())
                {
                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;
                    if (parameters != null)
                        {
                            query.Parameters.AddRange(parameters.ToArray());
                        }
                    using (SqlDataReader reader = query.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                readAction(reader);
                            }
                        }
                }
            }
        }


    }
}
