using System;
using System.ComponentModel;

namespace FeedbackAnalyzer
{
    public class Review
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Дата")]
        public string DateText
        {
            get { return Date.ToString("dd.MM.yyyy"); }
        }

        [Browsable(false)]
        public DateTime Date { get; set; }

        [DisplayName("ФИО / Никнейм")]
        public string Author { get; set; }

        [DisplayName("Категория")]
        public string Category { get; set; }

        [DisplayName("Оценка")]
        public int Rating { get; set; }

        [DisplayName("Текст отзыва")]
        public string Comment { get; set; }
    }
}