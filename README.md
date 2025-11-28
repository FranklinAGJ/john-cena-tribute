# John Cena Tribute Website - Render Deployment

This is a complete ASP.NET Core 6.0 web application ready for deployment on Render.

## Features
- John Cena tribute pages
- Product catalog
- Shopping cart
- Contact form
- Admin panel
- SQLite database (auto-created on startup)

## Deploy to Render

### Option 1: Deploy from GitHub (Recommended)
1. Push this folder to a GitHub repository
2. Go to [Render Dashboard](https://dashboard.render.com/)
3. Click "New +" → "Web Service"
4. Connect your GitHub repository
5. Render will auto-detect the `render.yaml` and deploy

### Option 2: Deploy with Docker
1. Push this folder to a GitHub repository
2. Go to [Render Dashboard](https://dashboard.render.com/)
3. Click "New +" → "Web Service"
4. Select your repository
5. Choose "Docker" as the environment
6. Click "Create Web Service"

## Local Development

### Prerequisites
- .NET 6.0 SDK

### Run Locally
```bash
dotnet restore
dotnet run
```

Visit `http://localhost:5000`

## Admin Access
- Username: `admin`
- Password: `Admin123!`

## Environment Variables (Auto-configured)
- `ASPNETCORE_ENVIRONMENT`: Production
- `PORT`: Set automatically by Render

## Database
- Uses SQLite (wwe.db)
- Auto-created on first run
- Persists on Render's disk

## Project Structure
```
CenaTribute-Deploy/
├── Controllers/       # MVC Controllers
├── Data/             # Database context
├── Models/           # Data models
├── Views/            # Razor views
├── wwwroot/          # Static files (CSS, JS, images)
├── Program.cs        # Application entry point
├── Dockerfile        # Docker configuration
├── render.yaml       # Render deployment config
└── appsettings.json  # App configuration
```

## Support
For issues or questions, check the Render logs in your dashboard.
