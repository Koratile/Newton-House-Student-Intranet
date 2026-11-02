 INST7315-Task 3-Grp16
## Contributors
| Name | Student Number | Role |
|------|---------------|------|
| Arlo (Abby) Staples | ST10404431 | Lead developer |
| Hashmira Govender | ST10437073 | Frontend developer |
| Khumo Machoga | ST10396677 | Lead developer |
| Meira John Daniels | ST10356144 | Documentation and QA Tester |
| Sonali Ramsumar | ST10029895 | Documentation and Frontend developer |
| Taahir Basson | ST10282092 | Chatbot and mobile application|

##Documentation
## Documentation
- [User Manual (DOCX)](Documentation/UserManual.docx)
- [Task 2 Presentation (PPTX)](Documentation/INSY7315%20Task%202%20Presentation%20pt2.pptx)
- [Attendance Report (pdf)](Documentation/INSY7315%20Group16%20Attendance%20Hours%20Task%202.pdf)

# Newton House Student Intranet
A centralised communication platform connecting parents, teachers, and students in a secure and collaborative environment.

## Key Features:
- Parent and student dashboards - Includes attendance graph, timetable, upcoming assessments, latest notices, upcoming events and academic trends in a graph form.
- Notice dashboard - Includes notices such as upcoming events, emergency alerts, general updates and teacher/admin specific notices such as meetings. Teachers and admin users can create notices about upcoming events, academic information, general school updates and urgent announcements and admin can modify and delete notices.
- Academic Centre dashboard - Includes academic information such as subjects, marks, teachers, assessments, academic trends, report cards, teacher comments and learning support updates.
- Contacts dashboard - Includes contact information for student support, teachers (emails), extra lessons, reception, principal, deputy principal, admissions, finance, aftercare, estate manager, drivers and emergency contacts.
- Forms dashboard - Includes digital forms that allow parents to sign with a digital signature, excursions, tours, medical consent, productions, media consent, POPIA consent, school policies, indemnities and bus routes.
- Maps dashboard - Includes information and pinned locations for parking, drop-off/Pick-up zones, sports fields, preparatory campus, high school/college campus, aftercare and hall.
- Gallery dashboard - Includes photo and video galleries, production trailers, sports highlights ad podcast episodes.
- Side menu panel - Includes access to each dashboard

## Users:
- Administrators
- Teachers
- Parents
- Students
- Head of Department

## Design (UI/UX):
The websites layout was designed using the Newton House School website as inspiration and reference and was further refined based on feedback and recommendations gathered during meetings with the clients. The input gathered from these meetings helped the development team better align with expectations and requirements as it guided the build of the structure, navigation, visual design and user flow.

## Technology Stack
### Front End
| Technology | Purpose | Where |
|---|---|---|
| ASP.NET Core MVC (.NET 10) | Server-rendered web app | NewtonHouse |
| Razor Views | Templated HTML with C# | NewtonHouse/Views |
| Bootstrap 5 | Responsive layout | NewtonHouse/wwwroot/lib |
| Razor ViewModels | Merge data from several database tables into a single structure for View | NewtonHouse/ViewModels |
| Chart helper | Chart rendering for trends | NewtonHouse/ViewModels/Charts |
| Vanilla JS + fetch | Plain JavaScript used without external libraries or frameworks to add behaviour on top of server-rendered Razor pages + used to call APIs without a library | NewtonHouse/wwwroot/js |

### API 
| Technology | Purpose | Where |
|---|---|---|
| ASP.NET Core Web API (.NET 10) | RESTful JSON API | NewtonHouse.Api |
| Swagger/OpenAPI | API documentation and testing | NewtonHouse.Api/Program.cs |
| ApiResponse<T> | Standard response envelope | NewtonHouse.Core/Dtos/Common |
| DataAnnotations + ModelState | Request validation | NewtonHouse.Api/controllers |

### Shared Core
| Technology | Purpose | Where |
|---|---|---|
| NewtonHouse.Core (class library) | Shared models, DTOs, data, security | NewtonHouse.Core |
| AutoMapper | Copies data from one object type to another automatically | NewtonHouse.Core/Profiles |
| Type ApiClient | HTTP client for client that API calls | NewtonHouse.Core/Clients |
| CookieFowardHandler | Forwards identity cookie to API | NewtonHouse/Services |

### Data
| Technology | Purpose | Where |
|---|---|---|
| Entity Framework Core | ORM that bridges C# objects and relational database | NewtonHouse.Core/Data/DBContext.cs |
| SQL Server | Relational database | Azure SQL |
| EF Migrations | Schema updating and syncing  | NewtonHouse.Core/Data |
| DatabaseIntializer/DBSeeder | Schema and seed data on startup | NewtonHouse.Core/Infrastructure |

### Security
| Technology | Purpose | Where |
|---|---|---|
| ASP.NET Core Identity | User, roles, claims | NewtonHouse.Core/Security |
| BCryptPasswordHasher | Password hashing (bcrypt) | NewtonHouse.Core/Security/BcryptPasswordHasher.cs |
| AppClaimsPrincipalFactor | Custom claims injection | NewtonHouse.Core/Security/AppClaimsPrincipalFactory.cs |
| Cookie auth | Shared identity cookie between MVC and API | Program,cs in both projects |
| AppRoles | Role constants (Parent, Student, Teacher, Admin) | NewtonHouse.Core/Security/AppRoles.cs |
| LoginAttemptTracker | Brute-force protection | NewtonHouse.Core/Security/LoginAttemptTracker.cs |
| AllowedFileAttribute + FileUploadValidator | File upload validation | NewtonHouse.Core/Security |

### Hosting
| Technology | Purpose | Where |
|---|---|---|
| Microsoft Azure App Service | Hosts MVC + API | Azure |
| Azure SQL Database | SQL Server | Azure |
| Azure Virtual Network + Private Endpoint | Network isolation  | Azure |
| Azure Key Vault | Connection strings, secrets | Azure |
| Bicep | Infrastructure-as-code | NewtonHouse.Core/infra/main.bicep |

## Hosting Rationale
NewtonHouse is hosted on **Microsoft Azure** using a **Backend-for-Frontend (BFF)** topology.
### Why Azure
- First-party integration with ASP.NET Core, EF Core, and Identity. Microsoft creates both the framework and cloud platform therefore do not require glue code, adapters or third-party libraries.
- Fully managed PaaS therefore there is no OS to patch, no IIS to configure and no VM to administer which mean the development team are able to focus on the code for the application and not the platform.
### Why this shape
- **Single public entry point** — only the MVC app is exposed therefore the API trusts the forwarded Identity cookie
- **Decoupled apps** — Frontend (MVC) and backend (API) are deployed separately and can be modified and improved independantly
- **Isolated database** — Azure SQL sits behind a Private Endpoint with no public access
- **Defence in depth** — HTTPS/HSTS at the edge, Identity at the app, private network to the DB, Key Vault for secrets

## References
Anderson, R. and Galvan, D. (2026). ENFORCE HTTPS in ASP.NET core. [online] MicrosoftLearn. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/enforcing-ssl?view=aspnetcore-10.0&tabs=visual-studio%2Clinux-ubuntu [Accessed 5 Oct. 2026]. \
Buenning, M. (2024). What is input sanitization? | Definition | NinjaOne. [online] www.ninjaone.com. Available at: https://www.ninjaone.com/it-hub/endpoint-security/what-is-input-sanitization/ [Accessed 5 Oct. 2026]. \
GeeksforGeeks (2023). Repository design pattern. [online] GeeksforGeeks. Available at: https://www.geeksforgeeks.org/system-design/repository-design-pattern/ [Accessed 5 Oct. 2026]. \
GeeksforGeeks (2024). DBMS integrity constraints. [online] GeeksforGeeks. Available at: https://www.geeksforgeeks.org/dbms/dbms-integrity-constraints/ [Accessed 5 Oct. 2026]. \
Jain, T. (2024). Database indexing. [online] Medium. Available at: https://tarunjain07.medium.com/database-indexing-c19a663a3fa3 [Accessed 5 Oct. 2026]. \
JulCsc (2025). Understand and optimize dataflows refresh - Power BI. [online] Microsoft.com. Available at: https://learn.microsoft.com/en-us/power-bi/transform-model/dataflows/dataflows-understand-optimize-refresh [Accessed 5 Oct. 2026]. \
OWASP (2012). Cross-site request forgery prevention · OWASP cheat sheet series. [online] OWASP. Available at: https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html [Accessed 5 Oct. 2026]. \
OWASP (2021). Cross site scripting prevention - OWASP cheat sheet series. [online] OWASP.org. Available at: https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html [Accessed 5 Oct. 2026]. \
tdykstra (2025). Prevent cross-site scripting (XSS) in ASP.NET core. [online] Microsoft.com. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/cross-site-scripting?view=aspnetcore-10.0 [Accessed 5 Oct. 2026]. 
