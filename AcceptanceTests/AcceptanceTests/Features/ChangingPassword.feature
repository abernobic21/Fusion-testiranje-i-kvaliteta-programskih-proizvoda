Feature: ChangingPassword

As a user
I want to be able to change my password
Background:
	Given I have logged in using my Korisnik username and Password123 password


@failedPasswordChanging
Scenario: Failed password changing
	Given I am on the My profile window
	When I input <password> into the text box for password
	And I input <confirmPassword> into the text box for confirming password
	And I press the button for saving password
	Then I should see <message> error message for password changing

	Examples: 
	| password      | confirmPassword    | message                                     |
	|                |                | Popunite polja                              |
	|                | novaLozinka123 | Popunite polja                              |
	| novaLozinka123 |                | Popunite polja                              |
	| Password123    | Password123    | Nova lozinka ne može biti jednaka trenutnoj |
	| lozinka        | lozinka        | Lozinka mora imati barem 8 znakova          |

@successfulPasswordChanging
Scenario: Successful password changing
	Given I am on the My profile window
	When I input <password> into the text box for password
	And I input <confirmPassword> into the text box for confirming password
	And I press the button for saving password
	Then I should see Promijene spremljene success message for password changing

	Examples: 
	| password       | confirmPassword |
	| NewPassword123 | NewPassword123  |
	| -\**Speci@l**/-               | -\**Speci@l**/-|