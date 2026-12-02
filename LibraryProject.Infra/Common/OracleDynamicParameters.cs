using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace LibraryProject.Infra.Common
{
    /// <summary>
    /// Custom dynamic parameters provider for Oracle ODP.NET and Dapper.
    /// Sets BindByName = true and properly binds OracleDbType.RefCursor for SYS_REFCURSOR parameters.
    /// </summary>
    public class OracleDynamicParameters : SqlMapper.IDynamicParameters
    {
        private readonly List<OracleParameter> oracleParameters = new();

        public void Add(
            string name,
            object? value = null,
            OracleDbType? oracleDbType = null,
            ParameterDirection direction = ParameterDirection.Input,
            int? size = null)
        {
            var param = new OracleParameter
            {
                ParameterName = name,
                Direction     = direction
            };

            if (oracleDbType.HasValue)
                param.OracleDbType = oracleDbType.Value;

            if (size.HasValue)
                param.Size = size.Value;

            param.Value = value ?? DBNull.Value;
            oracleParameters.Add(param);
        }

        public void AddRefCursor(string name = "p_cursor")
        {
            oracleParameters.Add(new OracleParameter(name, OracleDbType.RefCursor, ParameterDirection.Output));
        }

        public T Get<T>(string name)
        {
            var param = oracleParameters.FirstOrDefault(p =>
                string.Equals(p.ParameterName, name, StringComparison.OrdinalIgnoreCase));

            if (param == null || param.Value == DBNull.Value)
                return default!;

            if (param.Value is Oracle.ManagedDataAccess.Types.OracleDecimal oracleDecimal)
            {
                return (T)Convert.ChangeType(oracleDecimal.Value, typeof(T));
            }

            return (T)Convert.ChangeType(param.Value, typeof(T));
        }

        public void AddParameters(IDbCommand command, SqlMapper.Identity identity)
        {
            if (command is OracleCommand oracleCommand)
            {
                oracleCommand.BindByName = true;
                foreach (var param in oracleParameters)
                {
                    oracleCommand.Parameters.Add(param);
                }
            }
        }
    }
}

