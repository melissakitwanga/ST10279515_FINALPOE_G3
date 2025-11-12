# ST10279515_FINALPOE_G3 Municipal Services

# Description:
------------
This is a C# .NET Framework Windows Forms application designed to streamline municipal service requests for citizens in South Africa. It allows residents to report issues, with features for location details, category selection, description, and file attachment.

# How to Compile and Run:
-----------------------
1.  Prerequisites:
    - A Windows operating system.
    - The .NET Framework (version 4.7.2 or later is recommended).
    - Visual Studio 2019/2022 (Community edition is free) or another C# IDE.

2.  Compilation and Execution using Visual Studio:
    a.  Open the project solution file (`MunicipalServiceSAppPOE.sln`) in Visual Studio.
    b.  Ensure the startup project is set to `MunicipalServicesApp`.
    c.  To compile, press `Ctrl+Shift+B` or go to Build -> Build Solution.
    d.  To run the application, press `F5` or click the "Start" button.

3.  Running the Executable:
    - After successful compilation, you can find the executable file in the project's `bin\Debug` folder: `MunicipalServicesApp.exe`.
    - Double-click this file to run the application without Visual Studio.

# How to Use the Software:
------------------------
1.  Main Menu:
    - Upon startup, you are presented with the main menu.
    - The "Local Events" and "Request Status" options are disabled as per the requirements.
    - Click the "Report Issues" button to report a new issue.
    - Click "Exit" to close the application.

2.  Reporting an Issue:
    - Location: Enter the address or location of the problem.
    - Category: Select the type of issue (e.g., Sanitation, Roads, Utilities) from the dropdown menu.
    - Description: Provide a detailed description of the issue in the large text box.
    - Attach File: Click the "Attach Image/Document" button to select a file from your computer. The file name will be displayed.
    - Engagement Feature: Notice the message above the submit button changes as you fill out the form, providing encouragement.
    - Submit: Click the "Submit Report" button to send your report. You will receive a confirmation message with a reference number.
    - Navigation: Click "Back to Main Menu" to return to the home screen.

3. Service Request Status:
   -Search: Enter a Request ID (e.g., SR001 or MS0001) to find specific requests
   -Status Filter: Filter requests by status (Pending, In Progress, Resolved, Closed, All Status)
   -Priority Filter: Filter requests by priority level (High, Medium, Low, All Priorities)
   -Data Grid View: View all service requests in a tabular format with detailed information
   -Request Hierarchy: Tree view showing requests organized by category
   -Priority Queue: Min-Heap implementation showing highest priority requests
   -Generate Report: Create comprehensive reports of filtered requests in text format

4. Advanced Data Structures:
   --------------------------------------------------------------------------

Binary Search Tree (BST) for efficient request searching
AVL Tree for balanced date-based organization
Min-Heap for priority-based request management
Graph for request relationship mapping
Local Events & Announcements:
Event List: Browse all community events and municipal announcements
Search: Find events by title, category, or location
Category Filter: Filter events by category (Environment, Government, Sports, etc.)
Event Details: Double-click any event or use "View Event Details" to see comprehensive information
Recently Viewed: Stack-based implementation showing your last viewed events (LIFO)
Personalized Recommendations: AI-driven suggestions based on:
Your interests (Set-based matching)
High-priority events (Keyword-based filtering)
Events you haven't viewed yet (Set difference operations)
Event Registration: Register for events directly from the details view
Advanced Data Structures:
Stack: Recently viewed events (LIFO principle)
Queue: Event chronological ordering (FIFO principle)
Dictionary: Category-based event organization
HashSet: Unique categories, user interests, viewed events, registrations
SortedSet: Alphabetically sorted event titles

Notes:
-------------------------------------------------------

All reported issues automatically appear in the Service Request Status system with IDs starting with "MS"
Sample service requests are pre-loaded with IDs starting with "SR" for demonstration
The system demonstrates real-world application of data structures in municipal service management
User interactions dynamically update recommendations and personalization features
All data structures work in concert to provide efficient and intelligent municipal service management.

This application serves as a comprehensive demonstration of data structure implementation in a practical municipal services context, providing citizens with an efficient platform for engaging with local government services.



