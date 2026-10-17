using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace HoaTuoi.Filters
{
    // Gắn [AdminOnly] lên Controller/Action chỉ dành cho quản trị
    public class AdminOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext ctx)
        {
            if ((ctx.HttpContext.Session["VaiTro"] as string) != "Admin")
            {
                ctx.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "TaiKhoan",
                    action = "DangNhap",
                    returnUrl = ctx.HttpContext.Request.RawUrl
                }));
            }
        }
    }

    // Gắn [DangNhapRequired] lên chức năng cần đăng nhập (vd: đặt hàng, lịch sử đơn)
    public class DangNhapRequiredAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext ctx)
        {
            if (ctx.HttpContext.Session["MaKH"] == null)
            {
                ctx.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "TaiKhoan",
                    action = "DangNhap",
                    returnUrl = ctx.HttpContext.Request.RawUrl
                }));
            }
        }
    }
}