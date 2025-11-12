# ST10279515_PART1 Municipal Services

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

4.  Running the Executable:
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

Notes:
------------
- The "Local Events and Announcements" and "Service Request Status" features are planned for future implementation and are currently disabled.
