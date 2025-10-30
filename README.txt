32998 .NET Application Development - Assignment 2  
Lawyer Case Management System  
Team Members: Yuhan Sun - 25168360, Zhonghe Wang - 25744879  

1. Project Overview  
This project aims to develop a case management system for law firms to help lawyers efficiently view, search, edit, and record case information, with all actions logged automatically.  
The system is built using C# and WPF, with data stored locally in `.txt` files.  
It features a clean user interface, clear structure, and complete core functionality, suitable for daily use by legal professionals.

2. Main Functional Modules  
1. Login: Reads lawyer accounts from `lawyers.txt` and supports username/password authentication.  
2. CaseSearchView: Displays all cases with keyword search and "My Cases" filtering options.  
3. MyCasesView: Shows only the current lawyer’s cases, with options to view and create cases.  
4. CaseDetailsView: Displays detailed case info and allows navigation to logs or edit page.  
5. CreateCaseView: Allows lawyers to fill out a form to create new cases and automatically generates a log.  
6. EditCaseView: Enables lawyers to modify their assigned cases; all changes are recorded.  
7. ActivityLogView: Displays all logs associated with the selected case in reverse chronological order.

3. Technical Details  
- UI built with C# and WPF  
- Follows a 3-layer structure: Interface + Service + Repository  
- Uses `System.IO` for reading/writing `.txt` files  
- Implements LINQ and Lambda expressions for filtering and querying  
- Uses a generic `GenericRepository<T>` for data operations  
- Fully tested with NUnit, covering core logic like authentication, case creation, and activity logging  

4. Project Structure  
- Models: Contains classes for `Case`, `Lawyer`, and `ActivityLog`  
- Services: Includes services for authentication, case management, and logging (interface-based)  
- Views: Contains all WPF windows (Login, CaseSearch, MyCases, etc.)  
- Data: Stores text files (`cases.txt`, `lawyers.txt`, `activitylogs.txt`)  
- Tests: Includes unit test files for core service logic  

5. How to Run  
- Open the solution in Visual Studio 2022  
- Run `LoginWindow.xaml` to start the application  
- After logging in, users can browse, create, and edit cases  
- Navigate to the `Tests` folder and use Test Explorer to run unit tests

6. Sample Account  
Account: zhang
password:password123