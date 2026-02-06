namespace NurseGuideApp.Models
{
    /// <summary>
    /// واحد سازمانی در ساختار بیمارستان (مثل پذیرش، اقتصاد، IT، پرستاری، مدیریت)
    /// </summary>
    public class OrgUnit
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public override string ToString() => Name;
    }
}
