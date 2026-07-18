using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using MyBooks.Data;
using MyBooks.Data.Services;

namespace MyBooks;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
        ConnectionString = Configuration.GetConnectionString("DefaultConnection");
    }

    public string ConnectionString { get; set; }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();

        //Configure DBContext with SQL
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(ConnectionString));

        // Configure the Services
        services.AddTransient<BooksService>();
        services.AddTransient<AuthorService>();
        services.AddTransient<PublisherService>();
        // services.AddApiVersioning(o =>
        // {
            // o.DefaultApiVersion = new ApiVersion(1, 0);
            // o.AssumeDefaultVersionWhenUnspecified = true;
        // });
        services.AddSwaggerGen(c => { c.SwaggerDoc("v1", new OpenApiInfo { Title = "my_books", Version = "v1" }); });
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "my_books v1"));
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints => { endpoints.MapControllers(); });

        // AppDbInitializer.Seed(app);
    }
}