Feature: UpdatingUserData

As a user
I want to be able to change my username and  password

Background:
	Given I have logged in using my Korisnik username and Password123 password

Scenario: User profile display
	When I click the My profile option in the main menu
	Then I should see my profile


	