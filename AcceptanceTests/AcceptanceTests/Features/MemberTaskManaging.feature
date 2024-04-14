Feature: MemberTaskManaging

As a user
I want to be able to change status of the tasks that are assigned to me

Background: 
		Given  there is a task assigned to me
		And I have logged in using my ClanProjekta username and Password123 password 
		And I am on the details screen of the task 


Scenario: Starting a task 
	When I click the button for starting a task
	Then the status of the task should be U tijeku
	And I should see controls for making comments
	And I should see the button for giving the task for a review

Scenario: Giving a task for a review
	Given the task is in progress
	When I click the button for giving a task for a review
		Then the status of the task should be Čeka pregled
		And I should not be able to see the button for giving a task for a review anymore