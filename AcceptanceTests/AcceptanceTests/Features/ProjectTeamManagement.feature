@ProjectTeamManagementFeature
Feature: ProjectTeamManagement

As a project leader,
I want to update my projects


Background: 
	Given I have logged in using my leader username and pass password 
	And I am leading a project
	And I am on a Project details screen	

@RemoveMyself
Scenario: Removing myself from the project
	When I select myself in the Team members data grid
	And I click Remove member button
	Then I should see the "Voditelj se ne može obrisati" error message	

@RemoveTeamMember
Scenario: Removing team member from the project
	When I select user removeUser in the Team members data grid
	And I click Remove member button
	Then I should not see user removeUser in the Team members data grid