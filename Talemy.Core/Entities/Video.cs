using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class Video : IEntity
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string Url { get; private set; } = string.Empty;
        public int Order { get; private set; } // ترتيب الفيديو داخل الكورس
        public bool IsFree { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Foreign Key
        public int CourseId { get; private set; }

        // Navigation Property
        public Course Course { get; private set; } = null!;

        private Video() { }

        public static Video Create(string title, string description, string url, int order, int courseId, bool isFree = false)
        {
            var video = new Video();
            video.SetTitle(title);
            video.SetDescription(description);
            video.SetUrl(url);
            video.SetOrder(order);
            video.SetCourseId(courseId);
            video.IsFree = isFree;
            video.CreatedAt = DateTime.UtcNow;
            return video;
        }

        public void Update(string title, string description, string url, int order, bool isFree)
        {
            SetTitle(title);
            SetDescription(description);
            SetUrl(url);
            SetOrder(order);
            IsFree = isFree;
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        private void SetTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("عنوان الفيديو مطلوب");
            if (title.Length > 200)
                throw new DomainException("عنوان الفيديو لا يتجاوز 200 حرف");
            Title = title.Trim();
        }

        private void SetDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException("وصف الفيديو مطلوب");
            if (description.Length > 1000)
                throw new DomainException("وصف الفيديو لا يتجاوز 1000 حرف");
            Description = description.Trim();
        }

        private void SetUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new DomainException("رابط الفيديو مطلوب");
            if (url.Length > 500)
                throw new DomainException("رابط الفيديو لا يتجاوز 500 حرف");
            Url = url.Trim();
        }

        private void SetOrder(int order)
        {
            if (order < 1)
                throw new DomainException("ترتيب الفيديو يجب أن يكون أكبر من صفر");
            Order = order;
        }

        private void SetCourseId(int courseId)
        {
            if (courseId <= 0)
                throw new DomainException("الكورس غير صحيح");
            CourseId = courseId;
        }
    }
}