using Demo_Mvc_Session_2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
namespace Demo_Mvc_Session_2.Controllers
{
    public class MovieController:Controller
    {
        #region Action instructions
        //Conditions on Action Method to be considered as Action Method
        //The method must be public.
        //The method cannot be a static method.
        //The method cannot be an extension method.
        //The method cannot be a constructor, getter, or setter.
        //The method cannot have open generic types.
        //The method is not a method of the controller base class.
        //The method cannot contain ref or out parameters. 
        #endregion

        #region GetMovie Action
        //public void GetMovie(int? id)
        //{

        //} 
        #endregion

        #region Default URL
        public string Index()
        {
            return $"Hello From Index";
        } 
        #endregion

        #region Not Action Method
        //Not Action Method
        [NonAction]
        public void DeleteMovie(int id)
        {

        }
        #endregion

        #region Return String 
        //return string and then convert to browser
        // [HttpGet]
        //public string GetMovie(int? id,string name)
        //{
        //    return $"Name : {name} , Id : {id} ";
        //} 
        #endregion


        #region Return Content Result
        //public ContentResult GetMovie(int? id, string name)
        //{
        //    ContentResult result = new ContentResult();
        //    result.ContentType = "text/html";
        //    //result.StatusCode = 700;
        //    //Can use Enums of Status Codes
        //    result.StatusCode = StatusCodes.Status200OK;
        //    result.Content = $" Id : {id} ,  </br> Name = {name}  ";
        //    return result;
        //} 
        #endregion

        #region Shorthand of content result
        //public ContentResult GetMovie(int? id, string name)
        //{
        //    return Content(content: $" Id : {id}  </br>,  Name = {name}  ", contentType: "text/html");
        //}
        #endregion

        #region Return Action Result
        #region Return Mixed ActionResults
        public IActionResult GetMovie(int? id, string name)
        {
            if (id is null || id == 0)
                return BadRequest();
            else if (id < 10)
                return NotFound();
            else
                return Content(content: $" Id : {id}  </br>  Name = {name}  ", contentType: "text/html");
        }
        #endregion
        #endregion

        #region Redirect Action 
        public IActionResult Redirect()
        {
            return Redirect("https://www.netflix.com/eg-en");
        }
        #region Redirect on Action 
        public IActionResult RedirectToAction()
        {
            return RedirectToAction(actionName: nameof(GetMovie), controllerName: "Movie",routeValues :new { id=10});
        }
        #endregion
        public IActionResult RedirectToRoute()
        {
            return RedirectToRoute(routeName: "default", routeValues: new { Action = "GetMovie", Controller = "Movie" , id = 10 });
        }
        #endregion

        #region Test data with Postman
        #region Simple data

        #region Form
        [HttpPost]
        //public IActionResult Test([Fromorm]int? id, string name)
        //{
        //    return Content("");
        //}  
        #endregion
        #region From Qurey
        //public IActionResult Test([FromQuery] int? id, string name)
        //{
        //    return Content("");
        //}
        #endregion
        #endregion
        #region Complex data
        #region Data From Body
        //[HttpPost]
        //public IActionResult Test([FromBody] Movie movie)
        //{
        //    return Content("");
        //} 
        #endregion
        #region Data from Headers
        [HttpPost]
        //public IActionResult Test([FromBody] Movie movie)
        //{
        //    return Content("");
        //}
        //Cant Work with Complex data
        //public IActionResult Test([FromHeader]int ? id ,[FromHeader] string name)
        //{
        //    return Content("");
        //}
        #endregion

        #endregion
        #region Mixed data
        public IActionResult Test(int? id,  string name,Movie m , int[] arr)
        {
            return Content("");
        }
        #endregion
        #endregion

    }
}
