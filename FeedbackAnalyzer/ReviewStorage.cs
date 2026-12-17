using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;

namespace FeedbackAnalyzer
{
    /// <summary>
    /// Слой доступа к данным: хранение отзывов в базе данных SQLite (feedback.db).
    /// </summary>
    public static class ReviewStorage
    {
        public const string DatabaseFileName = "feedback.db";

        private static readonly string DatabasePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName);

        private static readonly string ConnectionString =
            "Data Source=" + DatabasePath + ";Version=3;";

        public static string DatabaseFullPath
        {
            get { return DatabasePath; }
        }

        /// <summary>
        /// Создает базу данных и таблицу reviews при первом запуске.
        /// Демонстрационные записи добавляются только один раз - когда файл базы
        /// создается впервые; удаленные пользователем отзывы не восстанавливаются.
        /// </summary>
        public static void InitializeDatabase()
        {
            bool isNewDatabase = !File.Exists(DatabasePath);

            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
CREATE TABLE IF NOT EXISTS reviews (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    review_date TEXT    NOT NULL,
    author      TEXT    NOT NULL,
    category    TEXT    NOT NULL CHECK (category IN ('Сервис', 'Качество товара', 'Скорость работы', 'ИТ-поддержка')),
    rating      INTEGER NOT NULL CHECK (rating BETWEEN 1 AND 5),
    comment     TEXT    NOT NULL,
    created_at  TEXT    NOT NULL DEFAULT (datetime('now'))
);
CREATE INDEX IF NOT EXISTS idx_reviews_category ON reviews(category);
CREATE INDEX IF NOT EXISTS idx_reviews_rating   ON reviews(rating);
CREATE INDEX IF NOT EXISTS idx_reviews_date     ON reviews(review_date);";
                    command.ExecuteNonQuery();
                }

                if (isNewDatabase && CountRows(connection) == 0)
                    SeedInitialData(connection);
            }
        }

        /// <summary>
        /// Загружает все отзывы из базы данных, упорядоченные по идентификатору.
        /// </summary>
        public static List<Review> LoadReviews()
        {
            InitializeDatabase();

            var reviews = new List<Review>();

            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
SELECT id, review_date, author, category, rating, comment
FROM reviews
ORDER BY id;";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime date;
                            if (!DateTime.TryParseExact(
                                Convert.ToString(reader["review_date"]),
                                "yyyy-MM-dd",
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.None,
                                out date))
                            {
                                continue;
                            }

                            reviews.Add(new Review
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Date = date,
                                Author = Convert.ToString(reader["author"]),
                                Category = Convert.ToString(reader["category"]),
                                Rating = Convert.ToInt32(reader["rating"]),
                                Comment = Convert.ToString(reader["comment"])
                            });
                        }
                    }
                }
            }

            return reviews;
        }

        /// <summary>
        /// Добавляет новый отзыв в базу данных с помощью параметризованного запроса.
        /// </summary>
        public static void SaveReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException("review");

            InitializeDatabase();

            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO reviews (review_date, author, category, rating, comment)
VALUES (@date, @author, @category, @rating, @comment);";

                    command.Parameters.AddWithValue("@date", review.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                    command.Parameters.AddWithValue("@author", review.Author);
                    command.Parameters.AddWithValue("@category", review.Category);
                    command.Parameters.AddWithValue("@rating", review.Rating);
                    command.Parameters.AddWithValue("@comment", review.Comment);
                    command.ExecuteNonQuery();
                }

                using (var idCommand = connection.CreateCommand())
                {
                    idCommand.CommandText = "SELECT last_insert_rowid();";
                    review.Id = Convert.ToInt32(idCommand.ExecuteScalar());
                }
            }
        }

        private static int CountRows(SQLiteConnection connection)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT COUNT(*) FROM reviews;";
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void SeedInitialData(SQLiteConnection connection)
        {
            var demoReviews = new List<Review>
            {
                new Review { Date = new DateTime(2026, 12, 1), Author = "Алексей Смирнов", Category = "Сервис", Rating = 5, Comment = "Быстро приняли ноутбук в ремонт, вежливый менеджер." },
                new Review { Date = new DateTime(2026, 12, 2), Author = "Марина К.", Category = "Качество товара", Rating = 2, Comment = "Купленный кабель перестал работать через два дня." },
                new Review { Date = new DateTime(2026, 12, 3), Author = "Дмитрий Волков", Category = "Скорость работы", Rating = 1, Comment = "Обещали диагностику за час, ждал почти два дня!" },
                new Review { Date = new DateTime(2026, 12, 4), Author = "Елена Иванова", Category = "ИТ-поддержка", Rating = 5, Comment = "Специалист помог удаленно настроить драйверы за 10 минут." },
                new Review { Date = new DateTime(2026, 12, 5), Author = "Игорь Петров", Category = "Сервис", Rating = 4, Comment = "Все хорошо, но долго искали заказ на выдаче." },
                new Review { Date = new DateTime(2026, 12, 6), Author = "Ольга Н.", Category = "Скорость работы", Rating = 2, Comment = "Очередь на кассе двигалась очень медленно." }
            };

            using (var transaction = connection.BeginTransaction())
            {
                foreach (var item in demoReviews)
                    InsertReview(connection, transaction, item);

                transaction.Commit();
            }
        }

        private static void InsertReview(SQLiteConnection connection, SQLiteTransaction transaction, Review review)
        {
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"
INSERT INTO reviews (review_date, author, category, rating, comment)
VALUES (@date, @author, @category, @rating, @comment);";

                command.Parameters.AddWithValue("@date", review.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                command.Parameters.AddWithValue("@author", review.Author);
                command.Parameters.AddWithValue("@category", review.Category);
                command.Parameters.AddWithValue("@rating", review.Rating);
                command.Parameters.AddWithValue("@comment", review.Comment);
                command.ExecuteNonQuery();
            }
        }
    }
}
