# Portfolio Deployment Guide

## Quick Deploy to GitHub Pages

### Option 1: Deploy from Main Branch

1. **Push your portfolio to GitHub:**
   ```bash
   git add portfolio/
   git commit -m "Add gaming portfolio website"
   git push origin main
   ```

2. **Enable GitHub Pages:**
   - Go to your repository: https://github.com/Prisha-Kaushik/technical-artist-tools
   - Click **Settings** → **Pages** (left sidebar)
   - Under "Source", select **Deploy from a branch**
   - Choose branch: **main**
   - Choose folder: **/portfolio**
   - Click **Save**

3. **Your portfolio will be live at:**
   ```
   https://prisha-kaushik.github.io/technical-artist-tools/portfolio/
   ```

### Option 2: Deploy as Root (Custom Domain Ready)

If you want the portfolio at the root of your repository:

1. Move files from `portfolio/` to repository root
2. In GitHub Pages settings, select `/ (root)` as the folder
3. Your portfolio will be at: `https://prisha-kaushik.github.io/technical-artist-tools/`

## Local Preview

Test your portfolio locally before deploying:

```bash
cd portfolio
python3 -m http.server 8000
```

Then open: `http://localhost:8000`

Or use Node.js:
```bash
npx serve portfolio
```

## Custom Domain (Optional)

1. Buy a domain (e.g., prishakaushik.dev)
2. Add a `CNAME` file in your repository root with your domain name
3. Configure DNS records at your domain provider:
   - Type: `CNAME`
   - Name: `@` or `www`
   - Value: `prisha-kaushik.github.io`

## Adding Game Screenshots/Videos

For better visual impact, add media to your portfolio:

1. **Create a `media` folder:**
   ```
   portfolio/
   ├── media/
   │   ├── unity-game-screenshot1.png
   │   ├── unity-game-screenshot2.png
   │   └── unity-game-demo.gif
   ```

2. **Update `index.html`** to include images:
   ```html
   <div class="project-media">
       <img src="media/unity-game-screenshot1.png" alt="Unity Game Screenshot">
   </div>
   ```

## Update Checklist

- [ ] Update contact information
- [ ] Add Unity game screenshots/videos
- [ ] Test all links (GitHub, LinkedIn)
- [ ] Preview on mobile devices
- [ ] Verify all projects are accurately described
- [ ] Test portfolio in different browsers

## Troubleshooting

**Portfolio not loading?**
- Check GitHub Pages settings are correct
- Wait 1-2 minutes for changes to propagate
- Clear browser cache

**Styles not showing?**
- Ensure `styles.css` is in the same folder as `index.html`
- Check file paths are correct (case-sensitive)

**Want to customize colors?**
- Edit CSS variables at the top of `styles.css`:
  ```css
  :root {
      --primary-color: #6366f1;
      --accent: #06b6d4;
      /* etc. */
  }
  ```
