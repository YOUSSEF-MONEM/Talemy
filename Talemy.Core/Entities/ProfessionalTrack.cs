using System;
using System.Collections.Generic;
using Talemy.Core.EntityInterfacesSupport;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class ProfessionalTrack : IEntity
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public string? ImageUrl { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private readonly List<TrackCourse> _trackCourses = new();
        public IReadOnlyCollection<TrackCourse> TrackCourses => _trackCourses.AsReadOnly();

        private ProfessionalTrack() { }

        public static ProfessionalTrack Create(string name, string? description = null, string? imageUrl = null)
        {
            var track = new ProfessionalTrack();
            track.SetName(name);
            track.SetDescription(description);
            track.SetImageUrl(imageUrl);
            track.IsActive = true;
            track.CreatedAt = DateTime.UtcNow;
            return track;
        }

        public void Update(string name, string? description = null, string? imageUrl = null)
        {
            SetName(name);
            SetDescription(description);
            SetImageUrl(imageUrl);
            MarkAsUpdated();
        }

        public void Activate()
        {
            if (IsActive)
                throw new DomainException("المسار مفعل بالفعل");
            IsActive = true;
            MarkAsUpdated();
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new DomainException("المسار موقوف بالفعل");
            IsActive = false;
            MarkAsUpdated();
        }

        public void AddCourse(int courseId, int order)
        {
            if (_trackCourses.Any(c => c.CourseId == courseId))
                throw new DomainException("الكورس مضاف بالفعل");

            if (order < 1 || order > _trackCourses.Count + 1)
                throw new DomainException("الترتيب غير صحيح");

            //  Shift
            foreach (var item in _trackCourses
                .Where(c => c.Order >= order)
                .OrderByDescending(c => c.Order))
            {
                item.ChangeOrder(item.Order + 1);
            }

            var trackCourse = TrackCourse.Create(Id, courseId, order);

            _trackCourses.Add(trackCourse);

            MarkAsUpdated();
        }
        public void RemoveCourse(int courseId)
        {
            var trackCourse = _trackCourses.FirstOrDefault(c => c.CourseId == courseId);

            if (trackCourse is null)
                throw new DomainException("الكورس غير موجود في المسار");

            var removedOrder = trackCourse.Order;

            _trackCourses.Remove(trackCourse);

            //  اقفل الفجوة
            foreach (var item in _trackCourses
                .Where(c => c.Order > removedOrder)
                .OrderBy(c => c.Order))
            {
                item.ChangeOrder(item.Order - 1);
            }

            MarkAsUpdated();
        }
        public void MoveCourse(int courseId, int newOrder)
        {
            var trackCourse = _trackCourses.FirstOrDefault(c => c.CourseId == courseId);

            if (trackCourse is null)
                throw new DomainException("الكورس غير موجود");

            if (newOrder < 1 || newOrder > _trackCourses.Count)
                throw new DomainException("الترتيب الجديد غير صالح");

            var currentOrder = trackCourse.Order;

            if (currentOrder == newOrder)
                return; // مفيش تغيير

            //  لو طالع لفوق
            if (newOrder < currentOrder)
            {
                foreach (var item in _trackCourses
                    .Where(c => c.Order >= newOrder && c.Order < currentOrder)
                    .OrderByDescending(c => c.Order))
                {
                    item.ChangeOrder(item.Order + 1);
                }
            }
            //  لو نازل لتحت
            else
            {
                foreach (var item in _trackCourses
                    .Where(c => c.Order <= newOrder && c.Order > currentOrder)
                    .OrderBy(c => c.Order))
                {
                    item.ChangeOrder(item.Order - 1);
                }
            }

            //  حط الكورس في مكانه الجديد
            trackCourse.ChangeOrder(newOrder);

            MarkAsUpdated();
        }

        // ══════════════════════════════════════════════════
        //               Private Setters
        // ══════════════════════════════════════════════════

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("اسم المسار مطلوب");
            if (name.Length > 100)
                throw new DomainException("اسم المسار لا يتجاوز 100 حرف");
            Name = name.Trim();
        }

        private void SetDescription(string? description)
        {
            if (description is not null && description.Length > 1000)
                throw new DomainException("الوصف لا يتجاوز 1000 حرف");
            Description = description?.Trim();
        }

        private void SetImageUrl(string? imageUrl)
        {
            if (imageUrl is not null && imageUrl.Length > 500)
                throw new DomainException("رابط الصورة لا يتجاوز 500 حرف");
            ImageUrl = imageUrl?.Trim();
        }

        private void MarkAsUpdated() => UpdatedAt = DateTime.UtcNow;
    }
}

// move to servis leyare
/*
 تانياً — ProfessionalTrack.AddCourse فيها مشكلة في الـ Id:
csharppublic void AddCourse(int courseId, int order)
{
// ...
var trackCourse = TrackCourse.Create(Id, courseId, order);
// ❌ لما بتنشئ ProfessionalTrack جديد والـ Id = 0
// لأن الـ Id بيتعين من الـ DB بعد الـ SaveChanges
// مش هيبقى صح هنا
}
الحل إن AddCourse وRemoveCourse وMoveCourse تتنقل للـ Service layer بدل ما تكونوا في الـ entity — لأنهم محتاجين يعرفوا الـ Id اللي بييجي من الـ DB. 

 */