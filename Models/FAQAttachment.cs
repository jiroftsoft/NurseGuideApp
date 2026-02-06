using System;

namespace NurseGuideApp.Models
{
    public class FAQAttachment
    {
        public int Id { get; set; }
        public int FaqId { get; set; }
        public string FileName { get; set; } = string.Empty;
        /// <summary>مسیر نسبی داخل پوشه Data (برای استقرار آفلاین)</summary>
        public string RelativePath { get; set; } = string.Empty;
        /// <summary>image / video / file</summary>
        public string Type { get; set; } = "file";
        public DateTime? CreatedAt { get; set; }
    }
}

