using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagement.CinemaManagement.DAL
{
    public class DBConnection
    {
        private string cnn = @"Data Source=.\sqlexpress;Initial Catalog=CinemaDB;Integrated Security=True;Trust Server Certificate=True";

        public DataTable ExecuteQuery(string query, object[] parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection context = new SqlConnection(cnn))
            {
                context.Open();

                SqlCommand command = new SqlCommand(query, context);


                if (parameters != null)
                {
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        command.Parameters.AddWithValue($"@param{i}", parameters[i]);
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);

                context.Close();
            }
            return data;
        }

        public int ExecuteNonQuery(string query, object[] parameters = null)
        {
            int affectedRows = 0;
            using (SqlConnection context = new SqlConnection(cnn))
            {
                context.Open();
                SqlCommand command = new SqlCommand(query, context);
                if (parameters != null)
                {
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        command.Parameters.AddWithValue($"@param{i}", parameters[i]);
                    }
                }
                affectedRows = command.ExecuteNonQuery();
                context.Close();
            }
            return affectedRows;
        }
    }
}
