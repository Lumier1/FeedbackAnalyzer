using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace FeedbackAnalyzer
{
    public static class ReviewStorage
    {
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reviews.csv");

        public static List<Review> LoadReviews()
        {
            var reviews = new List<Review>();

            if (!File.Exists(FilePath))
            {
                SeedInitialData();
            }

            string[] lines = File.ReadAllLines(FilePath, Encoding.UTF8);

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length < 5)
                    continue;

                DateTime date;
                int rating;

                if (!DateTime.TryParseExact(parts[0].Trim(), "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    continue;

                if (!int.TryParse(parts[3].Trim(), out rating))
                    continue;

                reviews.Add(new Review
                {
                    Date = date,
                    Author = parts[1],
                    Category = parts[2],
                    Rating = rating,
                    Comment = parts[4]
                });
            }

            return reviews;
        }

        public static void SaveReview(Review review)
        {
            bool fileExists = File.Exists(FilePath);

            using (var writer = new StreamWriter(FilePath, true, new UTF8Encoding(true)))
            {
                if (!fileExists)
                {
                    writer.WriteLine("Date;Author;Category;Rating;Comment");
                }

                string line = string.Format("{0};{1};{2};{3};{4}",
                    review.Date.ToString("dd.MM.yyyy"),
                    Sanitize(review.Author),
                    Sanitize(review.Category),
                    review.Rating,
                    Sanitize(review.Comment));

                writer.WriteLine(line);
            }
        }

        private static string Sanitize(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            return text
                .Replace(";", ",")
                .Replace("\r\n", " ")
                .Replace("\n", " ")
                .Replace("\r", " ")
                .Trim();
        }
        private static void SeedInitialData()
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

            foreach (var item in demoReviews)
            {
                SaveReview(item);
            }
        }
    }
}