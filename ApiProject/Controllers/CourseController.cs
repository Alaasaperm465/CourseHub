using ApiProject.DTOs;
using ApiProject.Models;
using ApiProject.Repository;
using ApiProject.UnitWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        //CourseRepo courseRepo;
        //GenericRepository<Course> courseRepo;
        UnitOfWork unitWork;
        public CourseController(UnitOfWork unitWork)
        {
            this.unitWork = unitWork;
        }

        [HttpGet]
        public ActionResult<List<CourseDto>> GetAllCourse()
        {
            //var courses = unitWork.GetAllCourses();
            var courses = unitWork._courseRepository.GetAll();
            var courseDtos = courses.Select(c => new CourseDto
            {
                CrsId = c.CrsId,
                CrsName = c.CrsName,
                CrsDuration = c.CrsDuration
            }).ToList();
            return Ok(courseDtos);
        }
        [HttpGet("GetByID{id}")]
        [Route("{id}")]   ///attribute routing ==>هيعمل كدا  api/[controller]/{id}
        public ActionResult<CourseDto> GetCourseById(int id)   //model binder 
        {
            var course = unitWork._courseRepository.GetById(id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }
        

        [HttpPost]
        public ActionResult<CourseDto> AddCourse(CourseDto coursedto)
        {
            var course = new Course
            {
                CrsId = coursedto.CrsId,
                CrsName = coursedto.CrsName,
                CrsDuration = coursedto.CrsDuration
            };
            unitWork._courseRepository.Add(course);
            return Ok(course);
        }
        [HttpPut("{id}")]
        public ActionResult UpdateCourse(int id, CourseDto coursedto)
        {
            var OldCourse = unitWork._courseRepository.GetById(id);
            if (OldCourse == null)
            {
                return NotFound();
            }
            OldCourse.CrsId = coursedto.CrsId;
            OldCourse.CrsName = coursedto.CrsName;
            OldCourse.CrsDuration = coursedto.CrsDuration;
            unitWork._courseRepository.Update(OldCourse);
            return Ok(OldCourse);
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteCourse(int id)
        {
            var course = unitWork._courseRepository.GetById(id);
            if (course == null)
            {
                return NotFound();
            }
            unitWork._courseRepository.Delete(id);
            return Ok();
        }
    }
}
