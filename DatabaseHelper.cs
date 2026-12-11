using System;
using Microsoft.Data.Sqlite;

namespace PhoneService
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Data Source=phoneservice.db";

        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Abonents (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        PhoneNumber TEXT NOT NULL,
                        CardCode TEXT NOT NULL,
                        Balance REAL NOT NULL,
                        IsBlocked INTEGER NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Bills (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AbonentId INTEGER NOT NULL,
                        AbonentName TEXT NOT NULL,
                        TotalAmount REAL NOT NULL,
                        Status TEXT NOT NULL
                    );
                ";
                command.ExecuteNonQuery();
            }
        }

        public static int SaveAbonent(Abonent abonent)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Abonents (Name, PhoneNumber, CardCode, Balance, IsBlocked)
                    VALUES ($name, $phone, $card, $balance, $blocked);
                    SELECT last_insert_rowid();
                ";
                command.Parameters.AddWithValue("$name", abonent.Name);
                command.Parameters.AddWithValue("$phone", abonent.PhoneNumber);
                command.Parameters.AddWithValue("$card", abonent.CardCode);
                command.Parameters.AddWithValue("$balance", (double)abonent.Balance);
                command.Parameters.AddWithValue("$blocked", abonent.IsBlocked ? 1 : 0);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static void UpdateAbonentStatus(int abonentId, decimal newBalance, bool isBlocked)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    UPDATE Abonents 
                    SET Balance = $balance, IsBlocked = $blocked 
                    WHERE Id = $id;
                ";
                command.Parameters.AddWithValue("$balance", (double)newBalance);
                command.Parameters.AddWithValue("$blocked", isBlocked ? 1 : 0);
                command.Parameters.AddWithValue("$id", abonentId);
                command.ExecuteNonQuery();
            }
        }

        public static void SaveBill(int abonentId, string abonentName, Bill bill)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Bills (AbonentId, AbonentName, TotalAmount, Status)
                    VALUES ($abonentId, $abonentName, $total, $status);
                ";
                command.Parameters.AddWithValue("$abonentId", abonentId);
                command.Parameters.AddWithValue("$abonentName", abonentName);
                command.Parameters.AddWithValue("$total", (double)bill.TotalAmount);
                command.Parameters.AddWithValue("$status", bill.IsPaid ? "Оплачено" : "Не оплачено");
                command.ExecuteNonQuery();
            }
        }
    }
}
