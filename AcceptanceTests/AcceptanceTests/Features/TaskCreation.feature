Feature: TaskCreation

As a project owner
I want to be able to create taska
And recieve clean error messages
So I can understand why my task creating attempt failed

Background: 
		Given I have logged in using my korime1 username and loyinka1 password 
		And I am on my project window
	
	@taskCreationWindowDisplay
	Scenario: Task creation window display
		When I click Create task button
		Then I should see the Task creation window

	@taskCreationWindowCancel
	Scenario: Task creation window cancel
		When I click Create task button
		And I click Cancel button
		Then I should not see the Task creation window

	@succesfullTaskCreation
	Scenario: Succesfull task creation
	Given Im on the Task Creation window
	When I input <taskName> in the task name field
	And I select <priority> in the priority dropdown
	And I input <due date> in the due date field
	And I input <description> in the description field
	And I select <user> in the task members field
	And I click Create task button
	Then I should be on my project window
	And I should see a task with <expectedTaskName> task name in the Task list

	Examples: 
	| taskName               | priority | due date                    | description            | user        | expectedTaskName       |
	| Nayiv yadatka 1        | Srednji  | 12. prosinca 2025. 23:59:00 | Opis yadatka 1         | korime1     | Naziv zadatka 1        |
	| Samo clan yaduyen      | Nizak    | 12. prosinca 2025. 0:00:00  | Samo clan yaduyen      | abernobic21 | Samo clan zaduzen      |
	| Vise yaduyenih clanova | Visok    | 12. prosinca 2025. 0:00:00  | Vise yaduyenih clanova | *           | Vise zaduzenih clanova |

	@failedTaskCreation
	Scenario: Failed task creation
	Given Im on the Task Creation window
	When I input <taskName> in the task name field
	And I select <priority> in the priority dropdown
	And I input <due date> in the due date field
	And I input <description> in the description field
	And I select <user> in the task members field
	And I click Create task button
	Then I should see a <errorMessage> Task creation message

	Examples: 
	| taskName        | priority | due date                   | description    | user    | errorMessage         |
	| Nayiv yadatka 2 |          | 12. prosinca 2025. 0:00:00 | Opis yadatka 1 | korime1 | Krivo upisani podaci |
	| Nayiv yadatka 2 | Visok    |                            | Opis yadatka 1 | korime1 | Krivo upisani podaci |
	| Nayiv yadatka 2 | Srednji  | 12. prosinca 2025. 0:00:00 |                | korime1 | Krivo upisani podaci |
	| Nayiv yadatka 2 | Nizak    | 12. prosinca 2025. 0:00:00 | Opis yadatka 1 |         | Krivo upisani podaci |
	|                 |          |                            |                |         | Krivo upisani podaci |
	|                 | Visok    | 12. prosinca 2025. 0:00:00 | Opis yadatka 1 | korime1 | Krivo upisani podaci |

	@takenTaskName
	Scenario: Taken task name
	Given A task with a task with actual name <actualTaskName> and name <taskName> exists
	And Im on the Task Creation window
	When I input <taskName> in the task name field
	And I select <priority> in the priority dropdown
	And I input <due date> in the due date field
	And I input <description> in the description field
	And I select <user> in the task members field
	And I click Create task button
	Then I should see a <errorMessage> Task creation message

	Examples: 
	| taskName        | priority | due date                   | description    | user    | errorMessage         | actualTaskName  |
	| Nayiv yadatka 1 | Visok    | 12. prosinca 2025. 0:00:00 | Opis yadatka 1 | korime1 | Krivo upisani podaci | Naziv zadatka 1 |

	@dueDateInPast
	Scenario: Due date in past
	Given Im on the Task Creation window
	When I input 1. travnja 2000. in the due date field
	And I click Create task button
	Then The due date field should be empty

	@longTaskName
	Scenario: Long task name
	Given Im on the Task Creation window
	When I input Jako dugi nayiv yadatka koji ima preko pedeset ynakova in the task name field
	And I click Create task button
	Then The task name field should have a maximum of 50 characters

	@longDescription
	Scenario: Long description
	Given Im on the Task Creation window
	When I enter a 530 characters long description in the description field
	And I click Create task button
	Then The description field should have a maximum of 500 characters