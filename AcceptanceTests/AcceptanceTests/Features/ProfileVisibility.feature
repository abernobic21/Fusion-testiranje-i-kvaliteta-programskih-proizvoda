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
	Then other users should see the Zahtjev poslan! message when trying to invite me to their project
	And I should have 1 new pending invites in my Pending invites window

@privateVisibility
Scenario: Changing visibility of user profile to private
	Given I am on the My profile window
	When I uncheck the checkbox for profile visibility
	Then other users should see the Korisnik ne postoji! message when trying to invite me to their project
	And I should have 0 new pending invites in my Pending invites window