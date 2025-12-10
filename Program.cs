namespace TestingMiddlewaresProj
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();



            app.MapWhen(context => new Random().Next(1,6) == 1,
                (IApplicationBuilder app) =>
                {
                    app.Run(async context =>
                    {
                        await context.Response.WriteAsync("Rate Limitin is in effect!");
                    });
                });

            //app.Use(async (context, next) =>
            //{
            //    context.Request.Headers.Append(
            //        "X-TimeStamp",
            //        DateTime.Now.ToLongDateString()
            //        );

            //    context.Response.Headers.Append(
            //      "X-Content-Type-Options",
            //      "nosniff"
            //      );

            //    await next();


            //});

            app.Map("/helloworld", (IApplicationBuilder app) =>
            {
                app.Run(async context =>
                {
                    await context.Response.WriteAsync("Hello World");
                });
            });

            app.Run();
        }
    }
}
