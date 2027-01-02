### &#x20;Task and Project Tracker – Testing Documentation



#### &#x20;1. Introduction



This document describes the unit testing carried out for the Task and Project Tracker application. The purpose of testing is to verify that the task management functionality works correctly and handles invalid operations appropriately.



#### &#x20;2. Testing Approach



Unit testing was carried out using the Microsoft Visual Studio MSTest framework.



A test repository (TestTaskRepository) was created to store tasks in memory during testing. This allows the TaskService methods to be tested without requiring actual JSON file storage.



#### &#x20;3. Test Cases and Results



|**Test case**|**Description**|**Expected result**|**Actual result**|
|-|-|-|-|
|AddTask ValidTask TaskIsAdded|Adds a valid task with a unique ID.|Task is added successfully.|Passed|
|GetTaskById\_ExistingTask\_ReturnsTask|Retrieves a task using an existing ID.|The correct task is returned.|Passed|
|AddTask DuplicateId ThrowsException|Attempts to add a task with an existing ID.|DuplicateTaskException is thrown.|Passed|
|UpdateTask\_ValidTask\_UpdatesTask|<br />Updates the title of an existing task.|The task title is updated successfully.|Passed|
|DeleteTask\_ExistingTask\_RemovesTask|Deletes an existing task.|The task is removed from the task list.|Passed|



#### &#x20;4. Test Execution Summary



The five unit tests were executed successfully in Visual Studio Test Explorer.



\- Total tests: 5

\- Passed: 5

\- Failed: 0

\- Skipped: 0

\- Test duration: 154 ms



#### &#x20;5. Evidence



The screenshot named `Unit\_Test\_Results.png` is stored in the `Documentation/Testing` folder. It shows the five successful unit tests in Visual Studio Test Explorer.



#### &#x20;6. Conclusion



All five unit tests passed successfully. The results demonstrate that the tested task management operations behave as expected, including handling duplicate task IDs.



