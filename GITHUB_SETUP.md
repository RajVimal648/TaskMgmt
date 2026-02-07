# GitHub Repository Setup Guide

This guide will help you upload the Task Management Application to GitHub.

---

## 📋 Prerequisites

- [ ] GitHub account created
- [ ] Git installed on your computer
- [ ] Project completed and tested locally

---

## 🚀 Step-by-Step GitHub Upload

### Step 1: Create a New Repository on GitHub

1. Go to [GitHub](https://github.com)
2. Click the **"+"** icon in the top right
3. Select **"New repository"**
4. Fill in the details:
   - **Repository name**: `TaskManagementApp` (or your preferred name)
   - **Description**: `A comprehensive Task Management Application built with ASP.NET Core MVC`
   - **Visibility**: Choose **Public** or **Private**
   - **DO NOT** initialize with README (we already have one)
   - **DO NOT** add .gitignore (we already have one)
5. Click **"Create repository"**

### Step 2: Initialize Git in Your Project

Open a terminal in your project directory (`d:\Dotnet Project`) and run:

```bash
# Initialize git repository
git init

# Add all files to staging
git add .

# Create initial commit
git commit -m "Initial commit: Complete Task Management Application with CRUD, search, and documentation"
```

### Step 3: Connect to GitHub Repository

Replace `YOUR_USERNAME` and `YOUR_REPO_NAME` with your actual GitHub username and repository name:

```bash
# Add remote repository
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO_NAME.git

# Verify remote was added
git remote -v
```

### Step 4: Push to GitHub

```bash
# Push to main branch
git branch -M main
git push -u origin main
```

### Step 5: Verify Upload

1. Go to your GitHub repository URL
2. Verify all files are uploaded
3. Check that README.md displays correctly

---

## 📝 Repository Description

Use this description for your GitHub repository:

```
A comprehensive Task Management Application built with ASP.NET Core 9.0 MVC. 
Features include full CRUD operations, advanced search/filtering, audit tracking, 
and responsive UI. Built using Code First approach with Entity Framework Core.

Tech Stack: ASP.NET Core MVC, C#, Entity Framework Core, SQL Server, Bootstrap 5
```

---

## 🏷️ Recommended Topics/Tags

Add these topics to your GitHub repository for better discoverability:

- `aspnet-core`
- `csharp`
- `entity-framework-core`
- `mvc`
- `task-management`
- `crud-application`
- `sql-server`
- `bootstrap`
- `dotnet`
- `code-first`

---

## 📂 Repository Structure Verification

After upload, your GitHub repository should show:

```
TaskManagementApp/
├── .gitignore                     ✅
├── README.md                      ✅
├── PROJECT_SUMMARY.md             ✅
├── Controllers/                   ✅
├── Models/                        ✅
├── Views/                         ✅
├── docs/                          ✅
│   ├── ER_Diagram.md
│   ├── Data_Dictionary.md
│   ├── Architecture.md
│   └── Quick_Start_Guide.md
├── Migrations/                    ✅
├── Properties/                    ✅
├── wwwroot/                       ✅
├── appsettings.json               ✅
├── Program.cs                     ✅
└── TaskManagementApp.csproj       ✅
```

---

## 🔒 Security Check

Before pushing, ensure:

- [ ] No passwords in connection strings
- [ ] No API keys in code
- [ ] No sensitive data in appsettings.json
- [ ] .gitignore is properly configured
- [ ] bin/ and obj/ folders are excluded

**Note**: The current connection string uses LocalDB, which is safe for public repositories.

---

## 📸 Add Screenshots (Optional but Recommended)

Create a `screenshots` folder and add images:

1. **Dashboard View**
   - Screenshot of the main task list
   - Save as `screenshots/dashboard.png`

2. **Create Task Form**
   - Screenshot of the create task page
   - Save as `screenshots/create-task.png`

3. **Task Details**
   - Screenshot of task details view
   - Save as `screenshots/task-details.png`

Then update README.md to include:

```markdown
## Screenshots

### Dashboard
![Dashboard](screenshots/dashboard.png)

### Create Task
![Create Task](screenshots/create-task.png)

### Task Details
![Task Details](screenshots/task-details.png)
```

---

## 🎯 GitHub Repository Settings

After upload, configure these settings:

### 1. About Section
- Add description
- Add website URL (if deployed)
- Add topics/tags

### 2. Enable Features
- ✅ Issues (for bug tracking)
- ✅ Wiki (for additional documentation)
- ✅ Discussions (optional)

### 3. Branch Protection (Optional)
- Protect main branch
- Require pull request reviews
- Require status checks

---

## 📋 Post-Upload Checklist

- [ ] Repository is public/private as intended
- [ ] README.md displays correctly on GitHub
- [ ] All files are uploaded
- [ ] .gitignore is working (bin/, obj/ not uploaded)
- [ ] Description and topics are added
- [ ] License file added (if applicable)
- [ ] Screenshots added (optional)

---

## 🔗 Share Your Repository

After successful upload, share your repository URL:

```
https://github.com/YOUR_USERNAME/TaskManagementApp
```

---

## 🆘 Troubleshooting

### Problem: "Permission denied (publickey)"

**Solution**: Use HTTPS instead of SSH, or set up SSH keys:
```bash
# Use HTTPS URL
git remote set-url origin https://github.com/YOUR_USERNAME/YOUR_REPO_NAME.git
```

### Problem: "Repository not found"

**Solution**: Verify repository name and your GitHub username:
```bash
# Check current remote
git remote -v

# Update if needed
git remote set-url origin https://github.com/CORRECT_USERNAME/CORRECT_REPO.git
```

### Problem: "Failed to push some refs"

**Solution**: Pull first, then push:
```bash
git pull origin main --allow-unrelated-histories
git push -u origin main
```

---

## 📚 Additional Git Commands

### Update Repository After Changes

```bash
# Check status
git status

# Add changed files
git add .

# Commit changes
git commit -m "Description of changes"

# Push to GitHub
git push
```

### Create a New Branch

```bash
# Create and switch to new branch
git checkout -b feature-name

# Push branch to GitHub
git push -u origin feature-name
```

### View Commit History

```bash
git log --oneline
```

---

## 🎓 Submission Checklist

For assignment submission, ensure:

- [ ] Repository URL is accessible
- [ ] README.md is complete and professional
- [ ] All documentation is included
- [ ] Code is clean and commented
- [ ] Application builds successfully
- [ ] Database migrations are included
- [ ] .gitignore is properly configured

---

## 🏆 Best Practices

1. **Commit Messages**: Use clear, descriptive commit messages
2. **Regular Commits**: Commit frequently with logical changes
3. **Branch Strategy**: Use branches for new features
4. **Documentation**: Keep README.md updated
5. **Code Quality**: Maintain clean, readable code

---

## 📧 Repository URL Format

Your final repository URL will be:

```
https://github.com/YOUR_USERNAME/TaskManagementApp
```

Example:
```
https://github.com/johndoe/TaskManagementApp
```

---

## ✅ Success Criteria

Your repository is ready when:

- ✅ All files are uploaded to GitHub
- ✅ README.md displays correctly
- ✅ Repository has proper description and topics
- ✅ Code can be cloned and run by others
- ✅ Documentation is accessible and complete

---

**Good luck with your submission!** 🎉

---

**Last Updated**: February 7, 2026  
**Version**: 1.0.0
