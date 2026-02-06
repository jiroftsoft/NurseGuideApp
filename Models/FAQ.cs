namespace NurseGuideApp.Models
{
    public class FAQ
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public string? Category { get; set; }
        /// <summary>آخرین به‌روزرسانی مطلب - برای اطمینان کادر درمانی از بروز بودن</summary>
        public DateTime? LastUpdated { get; set; }
    }
}
