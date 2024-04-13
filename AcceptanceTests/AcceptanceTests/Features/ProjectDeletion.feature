@1stFeature
Feature: ProjectDeletion

As I project leader
I want to delete my projects

	Background: 
		Given I have logged in using my usertest username and 123 password 
		And I am leading a project
		And I am on My Projects window
	
	@DeleteProject1	
	Scenario: Project Deletion confiramtion box visibility
		When I select the project
		And I click Open project button
		And I click icon Delete project
		Then I should see a confirmation window for deleting a project
	
	@DeleteProject2
	Scenario: Confirm project deletion
		When I select the project
		And I click Open project button
		And I click icon Delete project
		And I click option Yes
		Then I should see the My projects window
		And the project should not exist in the data grid

	@DeleteProject3	
	Scenario: Cancel project deletion
		When I select the project
		And I click Open project button
		And I click icon Delete project
		And I click option No
		Then I should be back on the Project details window
