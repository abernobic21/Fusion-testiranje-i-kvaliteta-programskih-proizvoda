Feature: ProjectCreation

As a user
I want to be able to create new project
So that I can manage my projects


	Background: 
		Given I am logged in with username usertest and password 123

	Scenario: Project Creation window display
		Given I am on My Projects window
		When I click Create project button
		Then I should see the Project Creation window

	Scenario Outline: Invalid project details
		Given I am on My Projects window
		When I click Create project button
		And I do not enter one of the following: project name "<txtName>", budget "<txtBudget>", or deadline "<PART_TextBox>"
		And I click Create project button
		Then I should see an error message
	Examples:
	|txtName    |txtBudget  |PART_TextBox|
	|			|100	    |1.1.2029.   |
	|TKPPprojekt|	        |1.1.2029.	 |
	|TKPPprojekt|100        |            |
	|TKPPprojekt|           |            |
	|           |100        |            |
	|           |	        |1.1.2029.   |
	|           |	        |            |


	Scenario: Valid project details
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
		And I click option Yes