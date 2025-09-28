using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Proyecto_de_bd.Permisos
{
    public class Validarsesion: ActionFilterAttribute 
    {
       // public override void OnActionExecuting(ActionExecutingContext filterContext)
      //  {
   //         if (HttpContext.Current.Session["usuario"] == null)
        //    {

           //     filterContext.Result = new RedirectResult("~/Acceso/Login");
          //  }

           // base.OnActionExecuting(filterContext);


      //  }
    }
}
