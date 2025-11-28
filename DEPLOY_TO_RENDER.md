# 🚀 Deploy to Render - Quick Guide

## Step-by-Step Deployment

### 1. Prepare Your Repository
```bash
cd CenaTribute-Deploy
git init
git add .
git commit -m "Initial commit - Ready for Render"
```

### 2. Push to GitHub
```bash
# Create a new repository on GitHub first, then:
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO_NAME.git
git branch -M main
git push -u origin main
```

### 3. Deploy on Render
1. Go to https://dashboard.render.com/
2. Click **"New +"** → **"Web Service"**
3. Connect your GitHub account (if not already connected)
4. Select your repository
5. Render will auto-detect the `render.yaml` configuration
6. Click **"Create Web Service"**

### 4. Wait for Deployment
- Render will build your Docker image (takes 2-5 minutes)
- Once complete, you'll get a live URL like: `https://john-cena-tribute.onrender.com`

## ✅ What's Included
- ✅ Optimized Dockerfile for fast builds
- ✅ render.yaml for automatic configuration
- ✅ SQLite database (auto-created)
- ✅ All static files (images, CSS, JS)
- ✅ Production-ready settings

## 🔐 Admin Login
- **Username:** `admin`
- **Password:** `Admin123!`

## 🐛 Troubleshooting

### Build Fails?
Check Render logs for errors. Common issues:
- Missing files → Ensure all folders copied correctly
- Port issues → Already configured in Program.cs

### Site Not Loading?
- Wait 1-2 minutes after "Live" status
- Check Render logs for startup errors
- Verify PORT environment variable is set

### Database Issues?
- SQLite auto-creates on first run
- Data persists on Render's disk
- Check file permissions in logs

## 📝 Notes
- Free tier: App sleeps after 15 min of inactivity
- First request after sleep takes ~30 seconds
- Upgrade to paid plan for always-on service

## 🎉 That's It!
Your John Cena tribute site is now live on Render!
