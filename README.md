# NewsFlow

A news website built with **ASP.NET Core MVC** and hosted on **Azure**. It enables users to discover breaking news, search articles using text or voice, generate AI-powered summaries, monitor weather conditions, track electricity prices, and manage personalized subscriptions through a modern web interface. Readers can browse articles by category, comment, like, and subscribe. Admins manage content and moderate comments. Background work (image resizing, electricity prices, emails) runs in separate **Azure Functions**.


Built by a 3-person team as part of the Lexicon C# Full Stack Development program.

## 🌐 Live Demo

🚀 **Try NewsFlow AI:** https://newsflow-cpd7dkgzb7b7gggd.swedencentral-01.azurewebsites.net/

---
### News Publishing and Editorial Workflow

NEWS365FLOW includes a role-based editorial management system.

- Writers can create and submit news articles.
- Submitted articles enter a pending review queue.
- Editors review submitted articles.
- Editors can approve or reject articles.
- Rejection reasons are recorded and communicated to writers.
- Approved articles become available to readers.
- Editors can manage Editor's Choice articles.
- Articles can be archived when appropriate.
- Writer and editor notifications support the publishing workflow.

### Real-Time Breaking News

The application uses ASP.NET Core SignalR to provide real-time
notifications when new articles are published.

- Real-time communication between the server and connected browsers.
- Breaking news notifications for newly published articles.
- Article publication events broadcast through SignalR.
- Notifications can include article headlines and images.
- Readers receive updates without manually refreshing the page.

### AI-Powered Article Summarization

NEWS365FLOW integrates AI-powered article summarization.

- Generate summaries of news articles.
- Extract important information from article content.
- Display key points in a structured format.
- Help readers understand long articles more quickly.
- Integrates with Azure OpenAI services.

### Text-to-Speech with Azure AI Speech

Readers can listen to articles using Azure AI Speech.

- Convert article text into spoken audio.
- Uses Azure AI Speech SDK.
- Supports neural text-to-speech voices.
- Uses the Jenny Neural English voice.
- Audio playback is available directly in the browser.
- Premium access permissions are checked when required.

### Smart News Finder

The Smart News Finder provides AI-assisted news discovery.

- Search news using natural-language queries.
- Azure OpenAI integration for AI-assisted search.
- External news API integration.
- Discover news beyond the application's own articles.
- Search history and trending query functionality.

### Premium Subscription Management

The platform supports subscription-based access to premium articles.

- Monthly premium subscription plans.
- Stripe payment integration.
- Subscription status and expiration tracking.
- Subscription history.
- Premium article access control.
- Subscription confirmation emails.
- Automated subscription expiry reminders.
- Administrative subscription statistics and reporting.

### Administration and Analytics

Administrators can manage different parts of the platform.

- User and role management.
- News category management.
- Subscription administration.
- Subscription statistics dashboard.
- Contact message management.
- AI-assisted support message triage.
- Article and comment moderation.

## Features

**For readers**
- Browse articles on the front page, filtered by category
- Search articles by headline and content (navbar search box)
- Like articles and see view counters
- Comment on articles
- Register and log in
- Subscribe (payment via Stripe) with email confirmation
- Contact Us page and letter-to-the-editor form

**For admins**
- Admin role with protected pages
- Delete inappropriate comments
- Review AI-drafted replies to support messages, then approve or reject before sending

**Integrations and automation**
- Weather API with historical data saved to Azure Table Storage
- Hourly electricity spot prices saved to Azure Table Storage (`SpotPrices`)
- Article images uploaded to Azure Blob Storage, with resized copies (small and medium) created automatically
- Confirmation email sent after subscribing (separate Azure Function)
- Reminder email sent 3 days before a subscription expires (timer + queue)
- AI support triage using Azure OpenAI: classifies each message, sets priority (Urgent / Normal / Can wait), and drafts a reply

---

## Tech Stack

| Area | Technology |
|---|---|
| Backend | ASP.NET Core MVC, C# |
| Frontend | Razor Views, HTML, CSS, JavaScript |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Authorization | Role-Based Authorization |
| Artificial Intelligence | Azure OpenAI |
| Text-to-Speech | Azure AI Speech |
| Real-Time Communication | ASP.NET Core SignalR |
| Payments | Stripe (Test Mode) |
| Web Hosting | Microsoft Azure App Service |
| Serverless Computing | Azure Functions |
| Cloud Storage | Azure Blob Storage |
| Structured Cloud Storage | Azure Table Storage |
| Messaging | Azure Storage Queues |
| Image Processing | SkiaSharp |
| Monitoring | Azure Application Insights |
| Unit Testing | xUnit |
| CI/CD | GitHub Actions |
| Version Control | Git and GitHub |

---
## System Architecture

NEWS365FLOW follows the ASP.NET Core MVC architecture.

The application separates user interface components,
business logic, database operations, and external services.

### Architecture Overview

Browser / Client
       |
       v
ASP.NET Core MVC Application
       |
       +---- Controllers
       |
       +---- Services / Business Logic
       |
       +---- Entity Framework Core
       |           |
       |           v
       |      SQL Server
       |
       +---- Azure OpenAI
       |       - Article Summarization
       |       - Smart News Finder
       |       - Contact Message Triage
       |
       +---- Azure AI Speech
       |       - Article Text-to-Speech
       |
       +---- ASP.NET Core SignalR
       |       - Breaking News Notifications
       |
       +---- Stripe
       |       - Subscription Payments
       |
       +---- External APIs
       |       - Weather Information
       |       - Electricity Spot Prices
       |       - News Search
       |
       +---- Azure Storage
       |       - Blob Storage
       |       - Table Storage
       |       - Storage Queues
       |
       +---- Azure Functions
               - Image Resizing
               - Subscription Reminders
               - Electricity Price Updates
               - Weather Data Collection
               - Article Archiving
               - Weekly Newsletter
               
## Project Structure

```text
NewsFlow/
├── NewsFlow.slnx                     # Solution file
├── seed.sql                          # Sample data script
│
├── NewsFlow/                         # ASP.NET Core MVC web app
│   ├── Program.cs                    # App startup and service registration
│   ├── appsettings.json
│   ├── Areas/
│   │   └── Identity/                 # Login, register, account management pages
│   ├── Component/                    # WeatherSidebarViewComponent
│   ├── Controllers/                  # Account, Admin, Article, ContactUs, Editor, Faq,
│   │                                 # Home, NewsFinder, Newsletter, Search, SpotPrice,
│   │                                 # Subscribers, Subscription, Weather, Writer
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   ├── ApplicationUser.cs
│   │   └── Migrations/               # EF Core migrations
│   ├── Helpers/                      # EmailSender
│   ├── Hubs/                         # SignalR NotificationHub
│   ├── Interfaces/                   # Service interfaces (IArticleService, IWeatherService, ...)
│   ├── Models/
│   │   ├── DTOs/
│   │   ├── Hubs/
│   │   └── ViewModels/
│   ├── Services/                     # Business logic: AI summary and query, contact triage
│   │                                 # (Azure + fake), search, weather, spot price,
│   │                                 # text-to-speech, token generator, file handling
│   ├── Views/                        # Razor views, one folder per controller
│   │   ├── Shared/                   # Layout, footer, view components
│   │   └── ViewComponents/
│   └── wwwroot/                      # CSS, JS, images, client libraries
│
├── NewsFlow.ExpiryFunction/          # Timer + queue: subscription expiry reminder emails
├── NewsFlow.ResizeFunction/          # Blob trigger: image resize; hourly spot price timer
├── WeatherFunction/                  # Timer: saves hourly weather to Azure Table Storage
├── ArchiveArticlesFunction/          # Archives old articles
├── WeeklyNewsletter/                 # Weekly newsletter function
├── AzureOpenAI/                      # Azure OpenAI test console app
└── NewsFlow.Tests/                   # xUnit tests (search, comments, triage, tokens)
```

## Authentication and Authorization

NEWS365FLOW uses ASP.NET Core Identity for authentication
and role-based authorization.

### User Roles

| Role | Responsibilities |
|---|---|
| Administrator | Manages users, categories, subscriptions and administration |
| Editor | Reviews, approves, rejects and manages articles |
| Writer | Creates and submits articles for editorial review |
| Subscriber | Accesses premium news content with an active subscription |
| Guest | Browses publicly available articles |

Protected functionality is restricted according to
the authenticated user's permissions.


## Editorial Publishing Workflow

The application provides a structured publishing process
for managing news content.

1. A writer creates a news article.
2. The article is submitted for editorial review.
3. The article enters the pending review queue.
4. An editor reviews the content.
5. The editor approves or rejects the article.
6. Approved articles become available to readers.
7. Rejected articles include a rejection reason.
8. Writers receive notifications about editorial decisions.
9. Published articles can trigger real-time SignalR notifications.

This workflow separates article creation from editorial approval.

---
## Screenshots

### 🏠Homepage
Screenshots/homepage.png

Main dashboard displaying the latest news articles, trending topics, weather information, and quick access to AI-powered features.

### 🔍 News Finder
Screenshots/newsfinder.png

Search and discover news articles by keywords, categories, companies, locations, or custom filters with real-time results.

### 🤖 AI Summary
Screenshots/aisummary.png

Generate concise AI-powered summaries of lengthy news articles using Azure OpenAI, helping users understand key points quickly.

### 📄 Article View
Screenshots/article.png

Detailed article page displaying complete news content, publication details, source information, and AI-generated insights.

### 🚨 Breaking News
Screenshots/breakingnews.png

Dedicated breaking news section showcasing the most recent and important headlines from multiple trusted sources.

### 👨‍💼 Admin Dashboard
Screenshots/admin.png

Administrative panel for managing content, monitoring application activity, reviewing user searches, and maintaining platform settings.

### ✍️ Editor Dashboard
Screenshots/editor.png

Editor workspace for reviewing articles, managing content workflows, and publishing curated news updates.

### ⚡ Electricity Prices
Screenshots/electricity.png

Track electricity price data with detailed daily and hourly views to help users monitor energy costs.

### 🌦️ Weather Insights
Screenshots/weather.png

Weather dashboard with forecasts, historical weather trends, and visual charts for selected locations.

### 📞 Contact Ustriage
Screenshots/contactustriage.png

Contact and support page allowing users to submit inquiries, feedback, or request assistance.

### 💳 Subscription Management
Screenshots/subscription.png

Subscription page where users can manage plans, access premium features, and control account preferences.

### 📊 Subscription Statistics
Screenshots/subscriptionstatistics.png

Analytics dashboard providing subscription trends, customer growth metrics, and platform usage statistics.

## 🎤 Project Presentation

📥 **[Download Presentation (PPTX)](docs/NEWS365FLOW_Final_Lexicon_Presentation.pptx)**
A detailed presentation explaining the project architecture, features, AI integration, and implementation details.

Topics Covered:

Project Overview
Problem Statement
Solution Architecture
Azure OpenAI Integration
Voice Search Implementation
News Search & Filtering
Weather and Electricity Features
Subscription Management
Future Enhancements

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (version used by the project)
- SQL Server or LocalDB
- An Azure Storage account (or the [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) emulator)
- [Azure Functions Core Tools](https://learn.microsoft.com/azure/azure-functions/functions-run-local)
- Stripe test account and Azure OpenAI access (for subscription and AI triage features)

## Deployment

- The web app is deployed to **Azure App Service**.
- Production settings (connection strings, API keys, Azure OpenAI config) are stored in **Azure App Settings**, not in code.
- A **GitHub Actions** workflow builds and deploys from the `master` branch.
- Branch flow: feature branch → `Development` → `master`.

---

## Security

- HTTPS only, with HTTPS redirection enabled
- Anti-forgery tokens on forms (`[ValidateAntiForgeryToken]`)
- Email confirmation tokens are generated with `RandomNumberGenerator` (32 bytes), expire after 24 hours, and are cleared after use
- Secrets are kept in User Secrets and Azure App Settings



## Team
-|Isuru| 
-|RajaSuriya|
-|Yazan|

---


