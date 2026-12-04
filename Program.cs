using Azure;
using Azure.AI.OpenAI;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Helpers;
using NewsFlow.Hubs;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using NewsFlow.Models.Hubs;
using NewsFlow.Services;
using NewsFlow.Services.AI;
using OpenAI;

namespace NewsFlow
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //  Stripe configuration
            var publishableKey = builder.Configuration["Stripe:PublishableKey"];

            var secretKey =
                builder.Configuration["Stripe:SecretKey"]
                ?? throw new InvalidOperationException(
                "Stripe Secret Key not configured.");
            Stripe.StripeConfiguration.ApiKey = secretKey;

            // Add services to the container.
            //var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            //builder.Services.AddDbContext<ApplicationDbContext>(options =>
            //    options.UseSqlServer(connectionString));
            //add lexicon db connection
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("LexiconConnection")));

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();
            builder.Services.AddScoped<IArticleService, ArticleService>();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();
            builder.Services.AddAntiforgery(options =>
            {
                options.HeaderName = "RequestVerificationToken";
            });

            //added for emailSender
            builder.Services.AddScoped<IEmailSender, EmailSender>();
           
            //added for create article
            builder.Services.AddScoped<IFileService, FileService>();
            builder.Services.AddScoped<IWriterService, WriterService>();

            //added for get full name and category name
            builder.Services.AddScoped<LookupService>();


            //added for speach
            builder.Services.AddScoped<ITextToSpeechService, TextToSpeechService>();

            //added for weather
            builder.Services.AddHttpClient<IWeatherService, WeatherService>();
            builder.Services.AddHttpClient<ISpotPriceService, SpotPriceService>();
            builder.Services.AddScoped<IContactUsTriageService, AzureContactUsTriageService>();

            //added for article summary
            builder.Services.AddScoped<IAiSummaryService, AiSummaryService>();


            //added for insights
            builder.Services.AddApplicationInsightsTelemetry(options =>
            {
                options.ConnectionString =
                    builder.Configuration["ApplicationInsights:ConnectionString"];
            });
            //added for signalR
            builder.Services.AddSignalR();

            //added for signalR
            builder.Services.AddSignalR();


            
            //added for AI query processor
            builder.Services.AddSingleton(sp =>
            {
                var endpoint =
                    builder.Configuration["AzureOpenAI:Endpoint"];

                var apiKey =
                    builder.Configuration["AzureOpenAI:ApiKey"];

                return new AzureOpenAIClient(
                    new Uri(endpoint!),
                    new AzureKeyCredential(apiKey!));
            });

            builder.Services.AddScoped<IAIQueryProcessor, AIQueryProcessor>();
            builder.Services.AddHttpClient<IExternalNewsService, ExternalNewsService>();
            builder.Services.AddScoped<ISearchHistoryService, SearchHistoryService>();


            //added for name day issue fix
            builder.Services.AddMemoryCache();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            //added  app.UseStaticFiles(); to test signalIR
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();
            app.MapHub<NotificationHub>("/notificationHub");

            //added for signalR
            app.MapHub<NewsHub>("/newshub");

            app.Run();

        }
    }

}