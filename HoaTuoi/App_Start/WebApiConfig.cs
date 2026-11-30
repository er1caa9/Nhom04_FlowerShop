using System.Web.Http;

namespace HoaTuoi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Cho phép dùng [Route]/[RoutePrefix] trên API Controller
            config.MapHttpAttributeRoutes();

            // Route mặc định: api/{controller}/{id}
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // Luôn trả về JSON (bỏ XML)
            config.Formatters.Remove(config.Formatters.XmlFormatter);
        }
    }
}
