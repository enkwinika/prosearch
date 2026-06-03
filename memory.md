# ProSearch (formerly CareerHub) Project Memory

This file serves as a continuous record of recent architectural and feature changes made to the platform. 

## 1. Brand Migration: CareerHub -> ProSearch
- **UI Rebrand:** Replaced user-facing "CareerHub" text with "ProSearch" across all `.cshtml` views (Navigation, Landing Page, Auth flows, Dashboards, and Admin Invoices).
- **Logo:** Generated and integrated a new logo (`prosearch_logo.png`) located in `Content/images/`.
- **Underlying Architecture:** To maintain code stability and prevent database schema breaks, the internal C# namespaces, project files (`CareerHub.csproj`), and entity models deliberately retained the `CareerHub` naming convention.

## 2. Visitor & Account Email Notification Systems
- **Service Implemented:** `Services/EmailService.cs` routes SMTP communication through `mail.prosearch.co.za` (Port 587) using `support@prosearch.co.za` credentials.
- **Visitor Notifications:** A background task triggers during the `Session_Start` event in `Global.asax.cs` to notify the admin (`enkwinika@gmail.com`) once per unique visitor session.
- **Candidate Account Activation Emails:**
  - Implemented the `SendActivationEmailAsync` method featuring a beautiful, professional, responsive HTML onboarding template.
  - Upon registering in `AuthController.cs`, candidate details are processed, and the secure activation token and URL are emailed instantly via a non-blocking background thread (`Task.Run`).
  - Removed all "Developer Note" simulated email warnings from `RegistrationSuccess.cshtml` to transition the app fully to its production email workflow.

## 3. Production Deployment Configuration
- **Web.Release.config:** An XML Document Transform file which automatically swaps configuration elements on release builds:
  - **Database Connection:** Replaces local `DefaultConnection` with live production database (`dazzler.aserv.co.za` / `proseaq8y6y3_db`).
  - **Cookie Security:** Injects `<httpCookies requireSSL="true" />` for production SSL protection.
  - **Demo Access Button Toggling:** Sets the `<add key="ShowDemoAccess" value="false" />` appSetting transform to cleanly disable/hide the "Demo Access" quick-login block from the public login screen on live.
- **Project Inclusion:** `Web.Release.config` was formally linked within `CareerHub.csproj` to ensure Visual Studio includes it during the FTP publish pipeline.
- **SSL/HTTPS Redirection & Cookie Security:** 
  - The live production server is configured to automatically redirect HTTP traffic to secure HTTPS (`https://prosearch.co.za`).
  - Added an XML Document Transform in `Web.Release.config` to inject `<httpCookies requireSSL="true" />` under `<system.web>`. This ensures the `ASP.NET_SessionId` and anti-forgery cookies are only transmitted over secure HTTPS channels, preventing session sniffing/hijacking in production.
  - Updated the launch URLs in all FTP publish profiles (`FTPProfile.pubxml` and `FtpPublish.pubxml`) to point to `https://prosearch.co.za` for automatic secure post-publish validation.

## 4. Live Database Initialization & Seed Data
- **Admin/Setup Migration Fix:** Previously, `RunMigration` in `AdminController.cs` executed raw SQL scripts (`ALTER TABLE`) which would fail on a completely empty live database since the base tables wouldn't exist yet.
- **Entity Framework Integration:** Added `_context.Database.CreateIfNotExists()` to execute *before* the raw SQL. This guarantees that EF generates the entire initial schema based on the C# models, allowing the raw SQL constraints to apply safely on top of it.
- **Deployment Workflow:** After publishing via FTP, the live database is securely initialized by navigating to the `/Admin/Setup` route and clicking the migrate button.
- **Default Admin Accounts Seeding:** Added raw SQL scripts in `RunMigration` to seed default Administrator accounts if they do not already exist in the database:
  - **Account 1:** `admin@prosearch.co.za` (Password: `AdminProSearch2026!`)
  - **Account 2:** `enkwinika@gmail.com` (Password: `AdminProSearch2026!`)

## 5. Candidate Dynamic CV, PDF Exporter, Email Sharing, and Work Experience History
- **Work Experience History Database Schema:**
  - Added a `WorkExperience` text column to the `Candidates` database table.
  - Configured `AdminController.RunMigration` to automatically run `ALTER TABLE [dbo].[Candidates] ADD [WorkExperience] NVARCHAR(MAX) NULL;` to ensure local and production live databases are updated.
- **Model Serialization & Architecture:**
  - Defined the `WorkExperienceEntry` class in C#.
  - Implemented a `[NotMapped]` property helper `WorkExperienceList` inside [Models/Candidate.cs](file:///c:/Users/enkwi/source/repos/CareerHub/Models/Candidate.cs#L64) that deserializes the JSON string array automatically for views, avoiding complex database table joins and maximizing data flexibility.
- **Dynamic Profile Form & UI Editor:**
  - Created an interactive, gorgeous **Work Experience Editor** card in [Views/Candidate/MyProfile.cshtml](file:///c:/Users/enkwi/source/repos/CareerHub/Views/Candidate/MyProfile.cshtml#L133) allowing candidates to input job title, company, duration, and achievements description, updating the array dynamically client-side and keeping the hidden C# form input in sync.
- **Full CV PDF Generation & Email Sharing:**
  - Designed the Public Profile Preview Card to loop and format these experience blocks beautifully.
  - Integrated `html2pdf.js` to render the profile card as A4 landscape PDF.
  - Enabled candidates to enter an email and securely share this CV PDF, generating it as a Base64 string client-side, posting it via AJAX, and dispatching it as a formal SMTP email attachment from `support@prosearch.co.za`.

## 6. Admin Registration Notification Alerts
- **Alert Dispatch Mechanism:** Added `SendRegistrationAlertEmailAsync` in `Services/EmailService.cs` which sends immediate notifications to the administrator (`enkwinika@gmail.com`) when any new account is registered.
- **Integration Points:**
  - **Candidate Registration:** Triggers inside `RegisterCandidate` action of `AuthController.cs` after the user is added to the database. Includes candidate's full name and email.
  - **Company Registration:** Triggers inside `RegisterCompany` action of `AuthController.cs` after the business model is saved. Includes company name and email.
  - **Execution Architecture:** Both notification workflows run in non-blocking background threads (`Task.Run`) to keep the user-facing registration flow instantaneous.

## 7. Version Control System & GitHub Integration
- **Git Initialization:** Set up Git version control locally in the [CareerHub](file:///c:/Users/enkwi/source/repos/CareerHub) project root.
- **Ignore Strategy:** Configured a tailored [.gitignore](file:///c:/Users/enkwi/source/repos/CareerHub/.gitignore) specifying exclusions for compiler/build outputs (`bin/`, `obj/`), Visual Studio state directories (`.vs/`), NuGet files (`packages/`, `nuget.exe`), and environment-specific/temporary folders to protect secrets and maintain codebase hygiene.
- **Remote Integration:** Linked the repository to GitHub at `https://github.com/enkwinika/prosearch.git`.
- **First Publish:** Staged all active codebase source files and successfully pushed the codebase to the remote `main` branch.
