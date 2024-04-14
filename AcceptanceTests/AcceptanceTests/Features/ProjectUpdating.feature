@ProjectUpdatingFeature
Feature: ProjectUpdating

As a project leader,
I want to update my projects

Background: 
	Given I have logged in using my usertest username and 123 password 
	And I am leading a project
	And I am on a Project details screen
	
@UpdateProjectWindow
Scenario: Update screen display
	When I click icon Update project
	Then I should see Project Updating window
	
@FailedProjectUpdate
Scenario Outline: Invalid project details
	When I click icon Update project
	And I edit the following: project name "<txtName>", budget "<txtBudget>", or description "<txtDescription>"
	And I click Save changes button
	Then I should see an error message
	Examples:
	|txtName     |txtBudget  |txtDescription|
	|			 |100	     |Moj opis2     |
	|TKPPprojekt2|	         |Moj opis2	    |
	|TKPPprojekt2|           |              |
	|            |100        |              |
	|            |	         |Moj Opis2     |
	|            |	         |              |

@SuccessfulProjectUpdate
Scenario: Update project with valid details
	When I click icon Update project
	And I edit the following: project name NPKprojekt, budget 5000 and description project
	And I click Save changes button
	Then Project data window should open