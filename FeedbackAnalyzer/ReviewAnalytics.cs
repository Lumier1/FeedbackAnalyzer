using System;
using System.Collections.Generic;
using System.Globalization;

namespace FeedbackAnalyzer
{
    public static class ReviewAnalytics
    {
        public const int MinCommentLength = 5;
        public const int MaxCommentLength = 500;

        public static readonly string[] Categories =
        {
            "Сервис",
            "Качество товара",
            "Скорость работы",
            "ИТ-поддержка"
        };

        // Валидация всех полей перед сохранением
        public static bool ValidateReview(
            string author,
            string dateText,
            string category,
            string ratingText,
            string comment,
            out DateTime parsedDate,
            out int parsedRating,
            out string errorMessage)
        {
            parsedDate = DateTime.MinValue;
            parsedRating = 0;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(author))
            {
                errorMessage = "Ошибка: поле «ФИО / Никнейм» не может быть пустым.";
                return false;
            }

            if (author.Trim().Length > 60)
            {
                errorMessage = "Ошибка: поле «ФИО / Никнейм» не должно превышать 60 символов.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(dateText) ||
                !DateTime.TryParseExact(dateText.Trim(), "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                errorMessage = "Ошибка: введите реальную дату в формате ДД.ММ.ГГГГ (например, 05.12.2026).";
                return false;
            }

            if (parsedDate > DateTime.Today.AddDays(1) || parsedDate.Year < 2020)
            {
                errorMessage = "Ошибка: дата должна быть актуальной (от 2020 года и не из будущего).";
                return false;
            }

            if (string.IsNullOrWhiteSpace(category) || Array.IndexOf(Categories, category) < 0)
            {
                errorMessage = "Ошибка: выберите категорию оценки из списка.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(ratingText) ||
                !int.TryParse(ratingText.Trim(), out parsedRating) ||
                parsedRating < 1 || parsedRating > 5)
            {
                errorMessage = "Ошибка: оценка должна быть целым числом от 1 до 5.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(comment) || comment.Trim().Length < MinCommentLength)
            {
                errorMessage = string.Format("Ошибка: введите текст отзыва (минимум {0} символов).", MinCommentLength);
                return false;
            }

            if (comment.Trim().Length > MaxCommentLength)
            {
                errorMessage = string.Format("Ошибка: текст отзыва не должен превышать {0} символов.", MaxCommentLength);
                return false;
            }

            return true;
        }

        // Расчет средней оценки с защитой от деления на ноль
        public static double CalculateAverageRating(List<Review> reviews)
        {
            if (reviews == null || reviews.Count == 0)
                return 0.0;

            double sum = 0;
            foreach (var r in reviews)
            {
                sum += r.Rating;
            }
            return Math.Round(sum / reviews.Count, 2);
        }

        // Расчет средней оценки по конкретной категории
        public static double CalculateAverageByCategory(List<Review> reviews, string category, out int count)
        {
            count = 0;
            if (reviews == null || reviews.Count == 0)
                return 0.0;

            var filtered = new List<Review>();
            foreach (var r in reviews)
            {
                if (string.Equals(r.Category, category, StringComparison.OrdinalIgnoreCase))
                {
                    filtered.Add(r);
                }
            }

            count = filtered.Count;
            return CalculateAverageRating(filtered);
        }

        // Выборка критических отзывов (оценка 1 или 2)
        public static List<Review> GetCriticalReviews(List<Review> reviews)
        {
            var critical = new List<Review>();
            if (reviews == null)
                return critical;

            foreach (var r in reviews)
            {
                if (r.Rating <= 2)
                    critical.Add(r);
            }
            return critical;
        }

        // Универсальная фильтрация списка отзывов
        public static List<Review> FilterReviews(
            List<Review> reviews,
            string category,
            int? rating,
            bool onlyCritical)
        {
            var result = new List<Review>();
            if (reviews == null)
                return result;

            foreach (var r in reviews)
            {
                if (!string.IsNullOrEmpty(category) &&
                    category != "Все категории" &&
                    !string.Equals(r.Category, category, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (onlyCritical)
                {
                    if (r.Rating > 2)
                        continue;
                }
                else if (rating.HasValue && r.Rating != rating.Value)
                {
                    continue;
                }

                result.Add(r);
            }

            return result;
        }

        // Сортировка списка отзывов по дате или оценке
        public static List<Review> SortReviews(List<Review> reviews, string sortMode)
        {
            var sorted = new List<Review>();
            if (reviews == null)
                return sorted;

            sorted.AddRange(reviews);

            switch (sortMode)
            {
                case "Дата: сначала новые":
                    sorted.Sort((a, b) => b.Date.CompareTo(a.Date));
                    break;
                case "Дата: сначала старые":
                    sorted.Sort((a, b) => a.Date.CompareTo(b.Date));
                    break;
                case "Оценка: от 5 к 1":
                    sorted.Sort((a, b) =>
                    {
                        int cmp = b.Rating.CompareTo(a.Rating);
                        return cmp != 0 ? cmp : b.Date.CompareTo(a.Date);
                    });
                    break;
                case "Оценка: от 1 к 5":
                    sorted.Sort((a, b) =>
                    {
                        int cmp = a.Rating.CompareTo(b.Rating);
                        return cmp != 0 ? cmp : b.Date.CompareTo(a.Date);
                    });
                    break;
            }

            return sorted;
        }

    }
}
