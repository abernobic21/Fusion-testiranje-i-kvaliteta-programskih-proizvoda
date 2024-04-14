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
	Then I shouldn't see user addUser in the Team members data grid

@CreateProjectWindow
Scenario: Team member adding window display
	When I click Add team member button
	Then I should see Team member adding window

@FailedInvitationSending
Scenario Outline: Invalid invitations
	When I click Add team member button
	And I write username "<username>"
	And I click Add team member button
	Then I should see a message: "<message>"
	Examples:
	| username      | message                 |
	|               | Korisnik ne postoji!    |
	| leader        | Korisnik je već pozvan! |  
	| userNotExists | Korisnik ne postoji!    |
	| member        | Korisnik je već pozvan! |
	| privateUser   | Korisnik ne postoji!    |
	| invitedUser   | Korisnik je već pozvan! |

@RefuseInvite
Scenario: Refuse invite to join the project 
	When I click Add team member button
	And I write the username addUser
	And I click Add team member button
	And the user addUser refuses to join the project
	Then the user addUser shouldn't see the project in his projects data grid
	And I shouldn't see user addUser in the Team members data grid

@AcceptInvite
Scenario: Accept invite to join the project 
	When I click Add team member button
	And I write the username addUser
	And I click Add team member button
	And the user addUser accepts to join the project
	Then the user addUser should see the project in his projects data grid
	And I should see user addUser in the Team members data grid