using System.Data;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;

namespace TasohaDesktopApp.Data
{
    public class StoredProcedureExecutor
    {
        public DataTable ExecuteDataTable(string commandText, CommandType commandType, params SqlParameter[] parameters)
        {
            using var connection = new SqlConnection(Session.ConnectionString);
            using var command = CreateCommand(connection, commandText, commandType, parameters);
            using var adapter = new SqlDataAdapter(command);

            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }

        public int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using var connection = new SqlConnection(Session.ConnectionString);
            using var command = CreateCommand(connection, procedureName, CommandType.StoredProcedure, parameters);

            connection.Open();
            return command.ExecuteNonQuery();
        }

        public object? ExecuteScalar(string commandText, CommandType commandType, params SqlParameter[] parameters)
        {
            using var connection = new SqlConnection(Session.ConnectionString);
            using var command = CreateCommand(connection, commandText, commandType, parameters);

            connection.Open();
            return command.ExecuteScalar();
        }

        private static SqlCommand CreateCommand(
            SqlConnection connection,
            string commandText,
            CommandType commandType,
            params SqlParameter[] parameters)
        {
            var command = new SqlCommand(commandText, connection)
            {
                CommandType = commandType,
            };

            if (parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return command;
        }
    }
}
