
using ApiProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiProject.Repository
{

    public class CourseRepo
    {
        ITI_newContext db;
        public CourseRepo(ITI_newContext context)
        {
            db = context;
        }
        public List<Course> GetAllCourse()
        {
            List<Course> course = db.Courses.ToList();
            return course;
        }
        public Course GetCourseById(int id)
        {
            Course course = db.Courses.Find(id);
            return course;
        }
        public Course AddCourse(Course coursedto)
        {
            var course = new Course
            {
                CrsId = coursedto.CrsId,
                CrsName = coursedto.CrsName,
                CrsDuration = coursedto.CrsDuration
            };
            db.Courses.Add(course);
            db.SaveChanges();
            return course;
        }
        public bool UpdateCourse( Course coursedto, int id)
        {
            var OldCourse = db.Courses.Find(id);
            if (OldCourse == null)
            {
                return false;
            }
            OldCourse.CrsName = coursedto.CrsName;
            OldCourse.CrsDuration = coursedto.CrsDuration;
            db.SaveChanges();
            return true;
        }
        public bool DeleteCourse(int id)
        {
            var course = db.Courses.Find(id);
            if (course == null)
            {
                return false;
            }
            db.Courses.Remove(course);
            db.SaveChanges();
            return true;
        }
    }
    }
