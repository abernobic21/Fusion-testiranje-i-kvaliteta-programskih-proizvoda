Feature: ProjectCreation

As a user
I want to be able to create new project
So that I can manage my projects


	Background: 
		Given I have logged in using my usertest username and 123 password 
		And I am on My Projects window
	
	@CreateProject1
	Scenario: Project Creation window display
		When I click Create project button
		Then I should see the Project Creation window
	
	@CreateProject2
	Scenario Outline: Invalid project details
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

	@CreateProject3
	Scenario: Valid project details
		When I click Create project button
		And I enter one the following: project name TKPPprojekt, budget 300, deadline 1.1.2029. and description FOI
		And I click Create project button
		Then I should see the My projects window
		And the created project should be visible in the data grid