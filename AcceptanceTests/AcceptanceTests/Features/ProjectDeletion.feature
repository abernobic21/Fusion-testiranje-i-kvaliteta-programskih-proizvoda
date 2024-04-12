@1stFeature
Feature: ProjectDeletion

As I project leader
I want to delete my projects

	Background: 
		Given I am logged in with username usertest and password 123
	
	Scenario: 3 Project Deletion confiramtion comfirmal
		When I click on the project
		And I click Open project button
		Then Project data window opens
		And I click icon Delete project
		And I should see an confirmation window for deleting a project
		And I click option Yes

	
	Scenario: 2 Project Deletion confiramtion refusal
		Given I am on My Projects window
		When I click Create project button
		And I enter one the following: project name TKPPprojekt, budget 300, deadline 1.1.2029. and description FOI
		And I click Create project button
		Then I should see the My projects window
		When I click on the project
		And I click Open project button
		Then Project data window opens
		And I click icon Delete project
		And I should see an confirmation window for deleting a project
		And I click option No
