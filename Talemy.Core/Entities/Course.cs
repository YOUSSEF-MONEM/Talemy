using System;
using System.Collections.Generic;
using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Enums;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class Course : IEntity
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public string? ImageUrl { get; private set; }
        public decimal Price { get; private set; }
        public bool IsFree => Price == 0;
        public bool IsPublished { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }


        public int InstructorId { get; private set; }


        // في Course entity
        private readonly List<TrackCourse> _trackCourses = new();
        public IReadOnlyCollection<TrackCourse> TrackCourses => _trackCourses.AsReadOnly();

        // ═══ Academic ═══
        public EducationalStageName? Stage { get; private set; }
        public int? YearNumber { get; private set; }
        public TermNumber? Term { get; private set; }

        // ═══ Navigation Properties ═══
        public User Instructor {  get; private set; }

        private readonly List<Video> _videos = new();
        public IReadOnlyCollection<Video> Videos => _videos.AsReadOnly();
        

        private Course() { }

        // ═══ Factory — Academic ═══
        public static Course CreateAcademic(
            string title,
            string? description,
            string? imageUrl,
            decimal price,
            EducationalStageName stage,
            int? yearNumber,
            TermNumber? term)
        {
            var course = new Course();
            course.SetTitle(title);
            course.SetDescription(description);
            course.SetImageUrl(imageUrl);
            course.SetPrice(price);
            course.SetAcademicInfo(stage, yearNumber, term);
            course.IsPublished = false;
            course.CreatedAt = DateTime.UtcNow;
            return course;
        }

        // ═══ Factory — Professional ═══
        public static Course CreateProfessional(
            string title,
            string? description,
            string? imageUrl,
            decimal price)
        {
            var course = new Course();
            course.SetTitle(title);
            course.SetDescription(description);
            course.SetImageUrl(imageUrl);
            course.SetPrice(price);
            course.IsPublished = false;
            course.CreatedAt = DateTime.UtcNow;
            return course;
        }

        // ══════════════════════════════════════════════════
        //                    Methods
        // ══════════════════════════════════════════════════

        public void Publish()
        {
            if (IsPublished)
                throw new DomainException("الكورس منشور بالفعل");
            if (InstructorId <= 0)
                throw new DomainException("رقم معرف محاضر الكورس لازم يكون اكبر من الصفر");
            IsPublished = true;
            MarkAsUpdated();
        }

        public void Unpublish()
        {
            if (!IsPublished)
                throw new DomainException("الكورس غير منشور بالفعل");
            IsPublished = false;
            MarkAsUpdated();
        }

        public void Update(string title, string? description, string? imageUrl, decimal price)
        {
            SetTitle(title);
            SetDescription(description);
            SetImageUrl(imageUrl);
            SetPrice(price);
            MarkAsUpdated();
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        private void SetTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("عنوان الكورس مطلوب");
            if (title.Length > 200)
                throw new DomainException("عنوان الكورس لا يتجاوز 200 حرف");
            Title = title.Trim();
        }

        private void SetDescription(string? description)
        {
            if (description is not null && description.Length > 2000)
                throw new DomainException("الوصف لا يتجاوز 2000 حرف");
            Description = description?.Trim();
        }

        private void SetImageUrl(string? imageUrl)
        {
            if (imageUrl is not null && imageUrl.Length > 500)
                throw new DomainException("رابط الصورة لا يتجاوز 500 حرف");
            ImageUrl = imageUrl?.Trim();
        }

        private void SetPrice(decimal price)
        {
            if (price < 0)
                throw new DomainException("السعر لا يمكن أن يكون سالباً");
            Price = price;
        }

        private void SetAcademicInfo(EducationalStageName stage, int? yearNumber, TermNumber? term)
        {
            if (!Enum.IsDefined(typeof(EducationalStageName), stage))
                throw new DomainException("المرحلة التعليمية غير صحيحة");

            if (stage == EducationalStageName.University)
            {
                // الجامعي — مش محتاج سنة أو ترم
                Stage = stage;
                YearNumber = null;
                Term = null;
                return;
            }

            // باقي المراحل — السنة والترم مطلوبين
            if (yearNumber is null)
                throw new DomainException("السنة الدراسية مطلوبة");

            if (term is null)
                throw new DomainException("الترم الدراسي مطلوب");

            int maxYear = stage switch
            {
                EducationalStageName.Elementary => 6,
                EducationalStageName.Middle => 3,
                EducationalStageName.High => 3,
                _ => throw new DomainException("المرحلة التعليمية غير صحيحة")
            };

            if (yearNumber < 1 || yearNumber > maxYear)
                throw new DomainException($"رقم السنة يجب أن يكون بين 1 و {maxYear} لهذه المرحلة");

            if (!Enum.IsDefined(typeof(TermNumber), term))
                throw new DomainException("الترم الدراسي غير صحيح");

            Stage = stage;
            YearNumber = yearNumber;
            Term = term;
        }

        private void MarkAsUpdated() => UpdatedAt = DateTime.UtcNow;
    }
}