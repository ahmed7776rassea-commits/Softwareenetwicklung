Software Development Project: Materials and Databases for Sustainability Platforms

Team Information

- **Team Members:**
  1. Mohamad Mounir Kallajo
  2. Mohamad Osama Alahmad
  3. Ahmed Rassea
- **Team:** Group 12
- **Semester:** SS 2024

Project Description

This project is a web application developed using ASP.NET, Vue.js, and MariaDB. It allows the management of materials and databases for sustainability platforms. This project extends an existing website by providing enhanced features for displaying and comparing LCIA (Life Cycle Impact Assessment) values for various materials. Users can view detailed information on flows and LCIA methods, and generate comprehensive reports in CSV and PDF formats. Additionally, the system allows for the addition of new materials along with their associated LCIA values.

Prerequisites

Here are the tools required to properly use the web application:

1. HeidiSQL Version 12.7
2. Visual Studio Version 2022
3. MariaDB Version 11.4.2-MariaDB
4. Node.js Version 20.15.0

Steps to Run the Application

1. Update the server name in the connection string in `appsettings.json` in the `Bookingplatform` project.
2. Open the Package Manager Console (Menu-bar\Tools\NuGet Package Manager\Package Manager Console).
3. Type `update-database` and press Enter.
4. Rebuild the entire solution.
5. Run the program.
6. Import the CSV files under `Data -> dataFilesCsv` (if having problems with the import data).

Technologies and Frameworks Used

A list of technologies used within the project:

1. **ASP.NET Core MVC:** Version 8.0
2. **Entity Framework:** Version 6.0

NuGet Packages

A list of NuGet packages used within the project:

1. ASP.NET Core MVC
2. Microsoft.EntityFrameworkCore.SqlServer
3. EntityFrameworkCoreTools
4. Microsoft.EntityFrameworkCore
5. Microsoft.VisualStudio.Web.CodeGeneration.Design
6. Microsoft.ASPNetCore.SpaProxy
7. Microsoft.Data.SqlClient
8. Microsoft.EntityFrameworkCore.Design
9. Microsoft.EntityFrameworkCore.InMemory
10. Moq
11. xUnit
12. xUnit.runner.visualstudio

Unit Testing

A list of technologies used for unit testing within the project:

1. **xUnit.net** - A popular testing framework for .NET.
2. **Moq** - A mocking framework used to isolate dependencies.
3. **Entity Framework Core In-Memory Database** - Used for creating in-memory databases for tests that require database operations.
4. **FluentAssertions** - A library that allows writing more expressive unit tests.

Using the Application

1. Ensure all the prerequisites mentioned above are installed.
2. Follow the steps to run the application locally.
3. Use the application to manage materials and databases for sustainability platforms.

License

This software is provided under the MIT License. For more information, see the LICENSE file.

Contact

For questions or support, please contact the team members or our product owner.

- **Name:** Dennis Maximilian Junger
- **Contact:** [Dennis.Junger@htw-berlin.de](mailto:Dennis.Junger@htw-berlin.de)
