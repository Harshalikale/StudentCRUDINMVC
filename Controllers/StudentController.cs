using StudentCRUDMVC.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace StudentCRUDMVC.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult AddStudent()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddStudent(StudentModel obj)
        {
            
            try
            { 

            if (ModelState.IsValid)
            {
                StudentRepository s = new StudentRepository();
                s.AddStudent(obj);
                return RedirectToAction("GetAllStudentDetails");
            }

            }
            catch (Exception ex)
            {
                ViewBag.Msg = ex.Message;
                return View();
            }
            return View();
        }
        public ActionResult GetAllStudentDetails()
        {
            StudentRepository obj = new StudentRepository();
            ModelState.Clear();
            return View(obj.GetAllStudents());

        }
        public ActionResult UpdateStudentDetails(int id)
        {
            StudentRepository obj = new StudentRepository();
            return View(obj.GetAllStudents().Find(Stu => Stu.Id == id));

        }
        [HttpPost]
        public ActionResult UpdateStudentDetails(int id, StudentModel obj)
        {
            if (ModelState.IsValid)
            {
                StudentRepository obj1 = new StudentRepository();
                obj1.UpdateStudent(obj);
                return RedirectToAction("GetAllStudentDetails");
            }
            return View(obj);
        }
        public ActionResult DeleteStudentDetails(int id)
        {
            if (ModelState.IsValid)
            {
                StudentRepository obj = new StudentRepository();
                obj.DeleteStudent(id);
                return RedirectToAction("GetAllStudentDetails");

            }
            return View();
        }
    }
}
    
    