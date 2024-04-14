Feature: TaskManagementfeature

As a project leader
I want to be able to manage all tasks in my project

Background: 
	Given I have logged in using my korime1 username and loyinka1 password 
	And I am on my project window

@finishNotStartedTask
Scenario: Finish not started task
	Given A task with status Nije započet exists
	When I select a task with status Nije započet in the List of tasks
	And I click OpenTask
	And I click FinishTask
	Then I should see Završen status in the status field

@finishInPorgressTask
Scenario: Finish inProgress task
	Given A task with status U tijeku exists
	When I select a task with status U tijeku in the List of tasks
	And I click OpenTask
	And I click FinishTask
	Then I should see Završen status in the status field

@finishAwaitingReviewTask
Scenario: Finish awaiting review task
	Given A task with status Čeka pregled exists
	When I select a task with status Čeka pregled in the List of tasks
	And I click OpenTask
	And I click FinishTask
	Then I should see Završen status in the status field

@returnForReworkAwaitingReviewTask
Scenario: Return for rework awaiting review task
	Given A task with status Čeka pregled exists
	When I select a task with status Čeka pregled in the List of tasks
	And I click OpenTask
	And I click ReturnForRework
	Then I should see U tijeku status in the status field

@commentInProgressTask
Scenario: Comment in progress task
	Given A task with status U tijeku exists
	When I select a task with status U tijeku in the List of tasks
	And I click OpenTask
	And I input Komentar in the Comment field
	And I click AddComment
	Then I should see Komentar in the List of comments
