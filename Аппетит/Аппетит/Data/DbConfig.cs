using System.Configuration;

namespace Аппетит.Data
{
    public static class DbConfig
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["АппетитСоединение"].ConnectionString;
    }
}