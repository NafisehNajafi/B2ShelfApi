using B2ShelfApi.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using BotDetect.Web;
using B2ShelfApi.Models;
using DinkToPdf;
using DinkToPdf.Contracts;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;
//using Nito.AsyncEx.Synchronous;



namespace B2ShelfApi
{
    public class Startup
    {

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            StaticConfig = configuration;


        }

        public IConfiguration Configuration { get; }
        public static IConfiguration StaticConfig { get; private set; }



        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

             services.AddTransient<IRegisterService, RegisterService>();
            services.AddTransient<ITokenService, TokenService>();


            services.AddMvc();

            services.AddCors(c =>
            {
               // c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

                 c.AddPolicy("AllowOrigin", options => options.WithOrigins("http://localhost:44821/").AllowAnyHeader().AllowAnyMethod().AllowCredentials());
            });

            //services.AddSwaggerGen();


            //services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new OpenApiInfo
            //    {
            //        Version = "v1",
            //        Title = "Employee API",
            //        Description = "Employee Management API",
            //        TermsOfService = new Uri("https://pragimtech.com"),
            //        Contact = new OpenApiContact
            //        {
            //            Name = "Venkat",
            //            Email = "kudvenkat@gmail.com",
            //            Url = new Uri("https://twitter.com/kudvenkat"),
            //        },
            //        License = new OpenApiLicense
            //        {
            //            Name = "PragimTech Open License",
            //            Url = new Uri("https://pragimtech.com"),
            //        }
            //    });
          //  });

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
                c.EnableAnnotations();


            });
            // If using IIS:
            //services.Configure<IISServerOptions>(options =>
            //{
            //    options.AllowSynchronousIO = true;
            //});

            //services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

            //services.AddControllers();
            //services.AddSignalR();
            //services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();
            //// Comment the next line if your app is running on the .NET Core 2.0
            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();



        }


        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {


            app.UseSwagger();
            //app.UseSwaggerUI(c =>
            //{
            //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee API V1");
            //});

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee API V1");
                c.RoutePrefix = string.Empty;
            });




            //app.UseSwagger();
            //app.UseSwaggerUI(c =>
            //{
            //    //c.SwaggerEndpoint("/app/swagger/v1/swagger.json", "My API V1");

            //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

            //});




            app.UseHttpsRedirection();
            app.UseRouting();

            //------CORS
            app.UseCors("AllowOrigin");


            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwaggerUI(c =>
                {
                    //  c.SwaggerEndpoint("/app/swagger/v1/swagger.json", "My API V1");

                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

                });

            }
            else
            {
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/app/swagger/v1/swagger.json", "My API V1");

                    //c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");

                });
               }

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                //  endpoints.MapHub<MessageHub>("/hubs/message");
            });


            // configure your application pipeline to use SimpleCaptcha middleware
            //app.UseSimpleCaptcha(Configuration.GetSection("BotDetect"));



            //  var task = CCLUB.API.Logic.IPGClient.SendVerificationCode("0069836541", "09125608740");
            // var result = task.WaitAndUnwrapException();


            //   CCLUB.API.Logic.IPGClient.SendVerificationCode("0069836541", "09125608740");

            //  CCLUB.API.Logic.IPGClient.FireProcess("0069836541", "09125608740","89108");

        }
    }
}
   
