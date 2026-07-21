using System.Configuration;

namespace Database_project
{
    /// <summary>
    /// Centralized database configuration helper.
    /// The Oracle connection string is read from App.config (connectionStrings section).
    /// To change the database credentials, update App.config only — do NOT hardcode credentials in source files.
    /// </summary>
    internal static class DbHelper
    {
        /// <summary>
        /// Returns the Oracle connection string defined in App.config under the key "OracleDbContext".
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["OracleDbContext"].ConnectionString;
            }
        }
    }
}
