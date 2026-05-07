using System.Data;
using Microsoft.Data.Sqlite;

namespace Lab9
{
    public class DatabaseManager
    {
        private string connectionString =
            @"Data Source=wnioski.db;";

        public void CreateTable()
        {
            using (SqliteConnection connection =
                   new SqliteConnection(connectionString))
            {
                connection.Open();

                string query =
                @"CREATE TABLE IF NOT EXISTS Wnioski (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,

                    NumerAlbumu TEXT,
                    ImieNazwisko TEXT,
                    Semestr TEXT,
                    Kierunek TEXT,

                    Przedmiot TEXT,
                    Punkty TEXT,
                    Prowadzacy TEXT,

                    Uzasadnienie TEXT,

                    DataStudenta TEXT,
                    PodpisStudenta TEXT,

                    Decyzja TEXT,

                    Komisja1 TEXT,
                    Komisja2 TEXT,
                    Komisja3 TEXT,

                    DataDecyzji TEXT,
                    PodpisDecyzji TEXT
                )";

                SqliteCommand command =
                    new SqliteCommand(query, connection);

                command.ExecuteNonQuery();
            }
        }

        public void SaveData(
            string numerAlbumu,
            string imieNazwisko,
            string semestr,
            string kierunek,

            string przedmiot,
            string punkty,
            string prowadzacy,

            string uzasadnienie,

            string dataStudenta,
            string podpisStudenta,

            string decyzja,

            string komisja1,
            string komisja2,
            string komisja3,

            string dataDecyzji,
            string podpisDecyzji
        )
        {
            using (SqliteConnection connection =
                   new SqliteConnection(connectionString))
            {
                connection.Open();

                string query =
                @"INSERT INTO Wnioski
                (
                    NumerAlbumu,
                    ImieNazwisko,
                    Semestr,
                    Kierunek,

                    Przedmiot,
                    Punkty,
                    Prowadzacy,

                    Uzasadnienie,

                    DataStudenta,
                    PodpisStudenta,

                    Decyzja,

                    Komisja1,
                    Komisja2,
                    Komisja3,

                    DataDecyzji,
                    PodpisDecyzji
                )

                VALUES
                (
                    @NumerAlbumu,
                    @ImieNazwisko,
                    @Semestr,
                    @Kierunek,

                    @Przedmiot,
                    @Punkty,
                    @Prowadzacy,

                    @Uzasadnienie,

                    @DataStudenta,
                    @PodpisStudenta,

                    @Decyzja,

                    @Komisja1,
                    @Komisja2,
                    @Komisja3,

                    @DataDecyzji,
                    @PodpisDecyzji
                )";

                SqliteCommand command =
                    new SqliteCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@NumerAlbumu", numerAlbumu);

                command.Parameters.AddWithValue(
                    "@ImieNazwisko", imieNazwisko);

                command.Parameters.AddWithValue(
                    "@Semestr", semestr);

                command.Parameters.AddWithValue(
                    "@Kierunek", kierunek);

                command.Parameters.AddWithValue(
                    "@Przedmiot", przedmiot);

                command.Parameters.AddWithValue(
                    "@Punkty", punkty);

                command.Parameters.AddWithValue(
                    "@Prowadzacy", prowadzacy);

                command.Parameters.AddWithValue(
                    "@Uzasadnienie", uzasadnienie);

                command.Parameters.AddWithValue(
                    "@DataStudenta", dataStudenta);

                command.Parameters.AddWithValue(
                    "@PodpisStudenta", podpisStudenta);

                command.Parameters.AddWithValue(
                    "@Decyzja", decyzja);

                command.Parameters.AddWithValue(
                    "@Komisja1", komisja1);

                command.Parameters.AddWithValue(
                    "@Komisja2", komisja2);

                command.Parameters.AddWithValue(
                    "@Komisja3", komisja3);

                command.Parameters.AddWithValue(
                    "@DataDecyzji", dataDecyzji);

                command.Parameters.AddWithValue(
                    "@PodpisDecyzji", podpisDecyzji);

                command.ExecuteNonQuery();
            }
        }

        public DataTable ReadData()
        {
            using (SqliteConnection connection =
                   new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Wnioski";

                SqliteCommand command =
                    new SqliteCommand(query, connection);

                SqliteDataReader reader =
                    command.ExecuteReader();

                DataTable table = new DataTable();

                table.Load(reader);

                return table;
            }
        }
    }
}