Feature: ProfileVisibility

As a user
I want to be able to chnage my visibility
Regarding other users being able to send me invites

Background: 
	Given I have logged in using my Korisnik username and Password123 password

@publicVisibility
Scenario: Changing visibility of user profile to public
	Given I am on the My profile window
	When I check the checkbox for profile visibility
	Then other users should be able to invite me to their projects
	And I should be able to see the invite in my Pending invites window
