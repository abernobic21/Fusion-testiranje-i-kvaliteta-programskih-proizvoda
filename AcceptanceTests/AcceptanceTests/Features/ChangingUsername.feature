Feature: ChangingUsername

As a user
I want to be able to change my username 

Background:
	Given I have logged in using my Korisnik username and Password123 password

Scenario: User profile display
	When I click the My profile option in the main menu
	Then I should see my profile

@failedUsernameChanging
Scenario: Failed username updating
	Given I am on the My profile window
	When I click the button for changing username
	And I input <username> into the text box for changing username
	And I click the button for saving username
	Then I should see <message> error message for username changing

	Examples: 
	| username   | message                   |
	|            | Popunite polje            |
	| ZauzetoIme | Korisničko ime je zauzeto |
	|*\-Ime-/*   |Korisničko ime ne smije sadržavati posebne znakove|

@successfulUsernameChanging
Scenario: Successful username updating
	Given I am on the My profile window
	When I click the button for changing username
	And I input NovoIme into the text box for changing username
	And I click the button for saving username
	Then the controls for updating username should dissapear
	And the new username NovoIme should be displayed

 
 
@longUsername
Scenario: Long new username
Given I am on the My profile window
	When I click the button for changing username
	And I input NovoKorisnickoImeSJakoPunoZnakova into the text box for changing username
	And I click the button for saving username
	Then I shouldn't be able to input more than 30 characters
	Then the controls for updating username should dissapear
	And the new username NovoKorisnickoImeSJakoPunoZnak should be displayed
