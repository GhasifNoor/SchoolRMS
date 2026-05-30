# School RMS — Setup Guide
## AL-Hadeed School Result Management System

---

## WHAT YOU NEED BEFORE STARTING
- Visual Studio 2022 (Community Edition is free — download from visualstudio.microsoft.com)
- SQL Server Management Studio 21 (you already have this ✅)
- SQL Server Express (free) — usually installed alongside SSMS

---

## STEP 1 — Check Your SQL Server Name

1. Open **SQL Server Management Studio (SSMS)**
2. When the "Connect to Server" dialog appears, note what is in the **Server name** field
3. Common values:
   - `.\SQLEXPRESS`  ← most common for SQL Server Express
   - `(localdb)\MSSQLLocalDB`
   - `localhost`
   - `YOUR-PC-NAME\SQLEXPRESS`

> **Keep this name handy — you'll need it in Step 4.**

---

## STEP 2 — Open the Project in Visual Studio

1. Open **Visual Studio 2022**
2. Click **"Open a project or solution"**
3. Navigate to this folder (`SchoolRMS`) and open `SchoolRMS.csproj`
4. Wait for Visual Studio to restore NuGet packages (bottom status bar will say "Ready" when done)

---

## STEP 3 — Restore NuGet Packages (if not automatic)

1. In Visual Studio, go to **Tools → NuGet Package Manager → Package Manager Console**
2. Type this command and press Enter:
   ```
   dotnet restore
   ```
   Or right-click the project in Solution Explorer → **Manage NuGet Packages** → click **Restore**

---

## STEP 4 — Set Your SQL Server Name

1. In Visual Studio, open the file: `Database\DB.cs`
2. Find this line near the top:
   ```csharp
   private static string _server = @".\SQLEXPRESS";
   ```
3. Change it to match YOUR SQL Server name from Step 1.
   For example if yours is `localhost`:
   ```csharp
   private static string _server = @"localhost";
   ```
4. Save the file (Ctrl+S)

> **The database `SchoolRMS_DB` will be created AUTOMATICALLY when you first run the app.**
> You do NOT need to run any SQL scripts manually.

---

## STEP 5 — Build and Run

1. Press **F5** or click the green ▶ **Start** button in Visual Studio
2. The application will launch
3. On first run, it automatically:
   - Creates the `SchoolRMS_DB` database in SQL Server
   - Creates all tables (Users, Students, Subjects, Results)
   - Inserts sample data

---

## STEP 6 — Login Credentials

| Username  | Password    | Role    |
|-----------|-------------|---------|
| admin     | admin123    | Admin   |
| teacher1  | teach123    | Teacher |
| 001       | student123  | Student |

> The student login username is the **Roll Number** (001 in this case).
> To add more student logins: Login as Admin → Go to Users → Add a new user with Role=Student and Username = the student's Roll No.

---


## FEATURES
- ✅ Login system (Admin / Teacher / Student roles)
- ✅ Student management (add, edit, delete, search)
- ✅ Subject management per class
- ✅ Enter marks with LIVE grade calculation as you type
- ✅ View results with filters (class, student, exam type, year)
- ✅ Automatic total, percentage, and grade calculation
- ✅ Print result cards
- ✅ Students can view only their own results
- ✅ Admin can manage users
- ✅ Dark emerald theme (completely different from your friend's blue design)
