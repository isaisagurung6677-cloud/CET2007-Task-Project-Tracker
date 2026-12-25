# Task and Project Tracker



### Project Overview



The Task and Project Tracker is a C# console-based application developed for the CET2007 Functional Application Design and Development assignment.

The application helps users manage tasks by recording their details, deadlines, priorities, statuses and assigned users.



### Technologies Used

\* C#

\* .NET

\* Visual Studio 2026

\* JSON for data persistence

\* Git and GitHub for version control

\* Trello for Agile project management



### Current Application Features

\* Add new tasks.

\* View all tasks.

\* Search for tasks by ID.

\* Update task details.

\* Delete tasks.

\* Generate task reports.

\* Sort tasks by priority.

\* Sort tasks by deadline.

\* Validate user input.

\* Save and load task information using JSON.

\* Record application activities in a log file.



#### Task Priorities

\* Low

\* Medium

\* High



#### Task Statuses

\* To Do

\* In Progress

\* Completed



##### How to Run the Application

1\. Download or clone this repository.

2\. Open TaskProjectTracker.slnx using Visual Studio 2026.

3\. Wait for the project to load.

4\. Build the solution.

5\. Run the application.



##### Data Storage

Task information is stored in a JSON file so that task records can remain available when the application is closed and reopened.



Application activities are recorded in a text log file.



##### Project Management

Trello is used to organise development activities using a Kanban board with Backlog, To Do, Doing, Testing and Done lists.

GitHub is used to maintain version control and record development progress.



##### Author

Student project – CET2007 Functional Application Design and Development.



##### Testing Instructions

The application includes a separate MSTest project named TaskProjectTracker.Tests.

To run the unit tests:

1. Open TaskProjectTracker.slnx in Visual Studio 2026.
2. Open the Test menu.
3. Select Test Explorer.
4. Click Run All Tests.
5. Check the test results.



##### The unit tests cover:

* Adding a valid task.
* Retrieving a task by ID.
* Checking duplicate task IDs.
* Updating an existing task.
* Deleting an existing task.

All five unit tests passed successfully during testing.

