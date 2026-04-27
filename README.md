# 🚀 FreeFlow: Project & Finance Management System
FreeFlow is a modern, web-based management application developed for the MIS (Management Information Systems) course. It is designed to help freelancers and project managers track their ongoing projects, client relationships, and financial earnings in one centralized dashboard.

# 💻 Technical Stack & Implementation
The project follows the MVC (Model-View-Controller) architectural pattern and leverages the following technologies:

Framework: ASP.NET Core MVC 8.0
ORM: Entity Framework Core
Database: Microsoft SQL Server
Frontend: HTML5, CSS3, Bootstrap 5 (for a responsive and dark-themed UI)

# 🛠 Key Features & Mandatory Requirements
This project strictly adheres to the core requirements of the assignment by implementing the following functionalities:

1. 📊 Interactive Dashboard
Serves as the primary entry point for the user.
Dynamically calculates and displays high-level summaries: Total Project Count, Total Earnings (summed from database), and Active Projects.

2. 📁 Project Inventory (CRUD Operations)
Provides a structured table view to list all projects retrieved from the SQL database.
Displays critical data such as Project Name, Client, Deadline, Fee, and current Status.

3. ➕ Data Persistence & Entry
Implemented a dedicated Create functionality.
Allows users to add new projects via a validated form, which pushes data directly to the SQL Server via Entity Framework Core.

4. 🗄 Database Management
Uses Code-First Migration to define and update the database schema.
The Project model ensures data integrity for financial values and date-time formats.

# 🏗 Project Structure
Models: Contains the Project entity and the AppDbContext.
Controllers: Features the HomeController for dashboard logic and ProjectController for data management.
Views: Razor pages used to render the dynamic data into a clean, professional user interface.
