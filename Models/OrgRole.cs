namespace NurseGuideApp.Models
{
    /// <summary>
    /// نقش در ساختار بیمارستان (مثل منشی، مسئول مدارک پزشکی، سوپروایزر، مترون)
    /// </summary>
    public class OrgRole
    {
        public int Id { get; set; }
        public int UnitId { get; set; }
        public string Name { get; set; } = string.Empty;
        /// <summary>وظایف و توضیحات نقش</summary>
        public string Duties { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        /// <summary>نام واحد (برای نمایش، از join یا پر کردن دستی)</summary>
        public string? UnitName { get; set; }
        public override string ToString() => string.IsNullOrEmpty(UnitName) ? Name : $"{Name} ({UnitName})";
    }
}
