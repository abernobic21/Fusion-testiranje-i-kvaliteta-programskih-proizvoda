Feature: TaskFiltering

As a user
I want to be able to filter tasks by status 
And if they are assigned to me

Background: 		
		Given I have logged in using my KorisnikSaZadacima username and Password123 password 
		And I am on a Project details screen

Scenario: Filtering tasks by status
	When I choose <status> status
	And I click Filter button
	Then I should see <number> tasks
	Examples: 
	| status       | number |
	| Nije započet | 1      |
	| U tijeku     | 2      |
	| Završen      | 1      |


Scenario: Filtering tasks that are assigned to me
	When I check the checkbox for filtering tasks by assignment
	Then I should see 2 tasks

Scenario: Removing status filter
	Given the tasks are filtered by U tijeku status
	When I click the icon for removing filter
	Then I should see 5 tasks

Scenario: Filtering by status and filtering tasks that are assigned to me
	When I choose Nije započet status
	And I click Filter button
	And I check the checkbox for filtering tasks by assignment
	Then I should see 1 tasks

	Scenario: Filtering tasks that are assigned to me and filtering by status
	When I check the checkbox for filtering tasks by assignment
	And I choose U tijeku status
	And I click Filter button
	Then I should see 1 tasks