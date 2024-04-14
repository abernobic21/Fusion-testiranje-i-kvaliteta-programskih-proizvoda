Feature: TaskDeletion

As a project leader
I want to be able to delete tasks of my project

Background: 
	Given I have logged in using my korime1 username and loyinka1 password 
	And I am on my project window
	And  A task with a task with actual name Zadatak za brisanje and name Zadatak ya brisanje exists

@deletingUncheckedTask
Scenario: Deleting unchecked task
	When I click Delete button
	Then I should not see a message box for deleting the task
	And I should see Zadatak za brisanje on the List of tasks

@messageBoxForDeletingTaskDisplay
Scenario: Message box for deleting task display
	When I click Zadatak za brisanje in the List of tasks
	And I click Delete button
	Then I should see a message box for deleting the task

@taskDeletionCancel
Scenario: Task deletion cancel
	When I click Zadatak za brisanje in the List of tasks
	And I click Delete button
	And I click Cancel button in the message box
	Then I should not see a message box for deleting the task
	And I should see Zadatak za brisanje on the List of tasks

@succesfulTaskDeletion
Scenario: Succesful task deletion
	When I click Zadatak za brisanje in the List of tasks
	And I click Delete button
	And I click Delete button in the message box
	Then I should not see a message box for deleting the task
	And I should not see Zadatak za brisanje on the List of tasks