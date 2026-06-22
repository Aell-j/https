using Npgsql;
using MyCinemaAPI.Models;

namespace MyCinemaAPI.Data
{
    public class DataBase
    {
        private readonly string connectionString = "Host=localhost;Port=5432;Database=MyFilmDB;Username=postgres;Password=12345";


            // ПОЛУЧИТЬ ВСЕ ФИЛЬМЫ
            public List<Film> GetAllFilms()
            {
                var films = new List<Film>();

                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SELECT * FROM Films", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            films.Add(new Film
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Description = reader.GetString(2),
                                Year = reader.GetInt32(3),
                                Avatar = reader.GetString(4)
                            });
                        }
                    }
                }
                return films;
            }

            // ПОЛУЧИТЬ ОДИН ФИЛЬМ
            public Film GetFilmById(int id)
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SELECT * FROM Films WHERE Id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Film
                                {
                                    Id = reader.GetInt32(0),
                                    Title = reader.GetString(1),
                                    Description = reader.GetString(2),
                                    Year = reader.GetInt32(3),
                                    Avatar = reader.GetString(4)
                                };
                            }
                        }
                    }
                }
                return null;
            }

            // ДОБАВИТЬ ФИЛЬМ
            public void AddFilm(Film film)
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(
                        "INSERT INTO Films (Title, Description, Year, Avatar) VALUES (@title, @desc, @year, @avatar)", conn))
                    {
                        cmd.Parameters.AddWithValue("@title", film.Title);
                        cmd.Parameters.AddWithValue("@desc", film.Description);
                        cmd.Parameters.AddWithValue("@year", film.Year);
                        cmd.Parameters.AddWithValue("@avatar", film.Avatar);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            // ОБНОВИТЬ ФИЛЬМ
            public void UpdateFilm(Film film)
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(
                        "UPDATE Films SET Title = @title, Description = @desc, Year = @year, Avatar = @avatar WHERE Id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@title", film.Title);
                        cmd.Parameters.AddWithValue("@desc", film.Description);
                        cmd.Parameters.AddWithValue("@year", film.Year);
                        cmd.Parameters.AddWithValue("@avatar", film.Avatar);
                        cmd.Parameters.AddWithValue("@id", film.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            // УДАЛИТЬ ФИЛЬМ
            public void DeleteFilm(int id)
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("DELETE FROM Films WHERE Id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        // СОЗДАТЬ ТАБЛИЦУ 
        public void CreateTableIfNotExists()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(@"
            CREATE TABLE IF NOT EXISTS Films (
                Id SERIAL PRIMARY KEY,
                Title TEXT NOT NULL,
                Description TEXT,
                Year INTEGER,
                Avatar TEXT
            )", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
    }
