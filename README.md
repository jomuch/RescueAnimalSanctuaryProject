# Rescue Animal Sanctuary

## Project Summary

The proposed Rescue Animal Sanctuary Management System is a web application using ASP.NET Core MVC to manage animal shelter operations, including tracking animals, diet assignments, activity logging, and staff task management. The project plan outlines features week by week, detailing concepts, goals, acceptance criteria, and test plans, covering modeling, dependency injection, CRUD operations, diagnostics, logging, and stored procedures for weeks 10 through 15.

## Project Plan

| Week | Concept                     | Feature                                         | Goal                                         | Acceptance Criteria                                                                                                     | Evidence in README.md                         | Test Plan                                                    |
| :--- | :-------------------------- | :---------------------------------------------- | :------------------------------------------- | :---------------------------------------------------------------------------------------------------------------------- | :-------------------------------------------- | :----------------------------------------------------------- |
| 10   | Modeling                    | Create Animal and Diet entities             | App can store animals and assign diets       | - [ ] Animals table created<br>- [ ] Diets table created<br>- [ ] Relationship works                                  | Implemented code; screenshots of DB tables    | Run migration; confirm tables exist in DB                    |
| 11   | Separation of Concerns / DI | Add IAnimalService to handle diet assignments | Move business logic out of controllers into services | - [ ] Service registered in DI<br>- [ ] Controller uses constructor injection<br>- [ ] Assignments processed correctly | Implemented code; screenshots of service registration | Call service via controller; verify diets assigned correctly |
| 12   | CRUD                        | Add Create/Edit/Delete forms for animals        | Users can manage animals via forms           | - [ ] Forms display<br>- [ ] Validation messages show<br>- [ ] Changes persist in DB                                     | Implemented code; screenshots of forms        | Add new animal, edit, delete, and confirm DB changes         |
| 13   | Diagnostics                 | Add /healthz endpoint                         | App reports database connectivity            | - [ ] Returns 200 OK when DB up<br>- [ ] Returns error when DB down                                                      | Code snippet; screenshot of curl output       | Stop DB and hit /healthz; verify response                  |
| 14   | Logging                     | Log every diet assignment                       | Track which animal receives which diet       | - [ ] Structured log created<br>- [ ] Contains animal and diet info                                                      | Code snippet; example logs                    | Assign diet and verify log output in console/file            |
| 15   | Stored Procedures           | Call SP: Top 5 animals by weight                | Generate leaderboard of heaviest animals     | - [ ] SP executes<br>- [ ] Results displayed correctly                                                                  | SP code; screenshot of results                | Run SP in app and DB; verify output                          |
| 16   | Deployment                  | Deploy app to Azure App Service                 | Make the application accessible in the cloud | - [ ] App Service created<br>- [ ] App builds and runs<br>- [ ] /healthz reachable<br>- [ ] One functional path works | Deployed URL; screenshots; README write-up    | Visit public URL; confirm health endpoint and one page load  |
## Week 16: Cloud Deployment to Azure

### Overview
For the final phase of this project, I deployed the Rescue Animal Sanctuary ASP.NET Core MVC application to a production cloud environment using Microsoft Azure. The solution architecture consists of an Azure App Service (F1 Free Tier) hosting the web application and an Azure SQL Database for persistent storage.

### Deployment Process & Security
I utilized Visual Studio's **Publish** feature to compile the application in `Release` mode and deploy the artifacts to the App Service. To strictly adhere to security best practices, I ensured that no production secrets were committed to the repository. Instead, I externalized the database connection string by configuring it directly in the **Azure App Service Environment Variables**. This allows the application to read the production credentials at runtime without exposing them in `appsettings.json`.

### Troubleshooting & Schema Migration
The most significant challenge I faced was applying the database schema. My local network environment blocked outbound traffic on Port 1433, preventing the `dotnet ef database update` command from reaching the Azure SQL server directly.

To resolve this, I implemented an **Offline Script Deployment** strategy:
1. I generated a raw SQL migration script locally using `dotnet ef migrations script`.
2. I logged into the **Azure Portal Query Editor** (which communicates via HTTPS/443 and bypasses the firewall block).
3. I executed the SQL script directly against the production database to create the necessary tables and relationships.

Finally, I resolved a startup crash (HTTP 500) by diagnosing a "Bitness" mismatch, switching the target runtime to **win-x86** to match the Azure Free Tier constraints.

### Evidence of Success
* **Public URL:** https://rescueanimalsanctuary-edbpcdczb4buekgp.eastus-01.azurewebsites.net/
* **Health Check:** The application includes a functional health probe at `/healthz` which confirms database connectivity.

[Insert Screenshot of Homepage Here]
[Insert Screenshot of Healthy /healthz response Here]