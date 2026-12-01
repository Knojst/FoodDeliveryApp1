using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace FoodDeliveryApp.Helpers
{
    public static class DbHelper
    {
        // Строка подключения: сервер, БД, пользователь belka, пароль Polina2901
        private static readonly string ConnectionString =
            "Server=localhost;Port=3306;Database=food_delivery;" +
            "Uid=belka;Pwd=Polina2901;CharSet=utf8mb4;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}