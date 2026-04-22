using System;
using System.Collections.Generic;
using System.Text;
using Talemy.Core.Exceptions;

namespace Talemy.Core.Entities
{
    public class TrackCourse
    {
        public int ProfessionalTrackId { get; private set; }
        public int CourseId { get; private set; }
        public int Order { get; private set; }  // ترتيب الكورس داخل المسار

        // Navigation
        public Course Course { get; private set; } = null!;
        public ProfessionalTrack Track { get; private set; } = null!;


        private TrackCourse() { }

        public static TrackCourse Create(int professionalTrackId, int courseId, int order)
        {
            var trackCourse = new TrackCourse();
            trackCourse.SetProfessionalTrackId(professionalTrackId);
            trackCourse.SetCourseId(courseId);
            trackCourse.SetOrder(order);
            return trackCourse;
        }
        public void ChangeOrder(int newOrder)
        {
            SetOrder(newOrder);
        }

        // Private Setters
        private void SetProfessionalTrackId(int professionalTrackId)
        {
            if (professionalTrackId <= 0)
                throw new DomainException("معرف المسار غير صالح");
            ProfessionalTrackId = professionalTrackId;
        }
        private void SetCourseId(int courseId)
        {
            if (courseId <= 0)
                throw new DomainException("معرف الكورس غير صالح");
            CourseId = courseId;
        }
        private void SetOrder(int order)
        {
            if (order <= 0)
                throw new DomainException("ترتيب الكورس يجب أن يكون اكبر من الصفر");
            Order = order;
        }
    }
}
