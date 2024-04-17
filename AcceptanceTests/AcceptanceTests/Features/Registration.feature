Feature: Registration

As a user who wants to register on the application
I want to recieve clean error messages
So that I can understand why my registration attempt failed.

@takenCredentials
Scenario: Taken credentials
	Given Im on the registration window
	When I input username <username>
	And I input email <email>
	And I input password
	And I input repeatPassword
	And I click registration button
	Then I should see Korisničko ime ili email već postoje error message on registration window

	Examples: 
	| username | email                        |
	| korime1  | fusiontesteremail2@gmail.com |
	| korime2  | fusiontesteremail1@gmail.com |

@failedRegistration
Scenario: Failed registration
	Given Im on the registration window
	When I input username <username>
	And I input email <email>
	And I input password <password>
	And I input repeatPassword <repeatPassword>
	And I click registration button
	Then I should see error message <errorMessage>

	Examples: 
	| username      | email                        | password | repeatPassword | errorMessage                                        |
	|               |                              |          |                | Ispunite sva polja                                  |
	|               | fusiontesteremail2@gmail.com | lozinka1 | lozinka1       | Ispunite sva polja                                  |
	| korime2       |                              | lozinka1 | lozinka1       | Ispunite sva polja                                  |
	| korime2       | fusiontesteremail2@gmail.com |          | lozinka1       | Ispunite sva polja                                  |
	| korime2       | fusiontesteremail2@gmail.com | lozinka1 |                | Ispunite sva polja                                  |
	| korime2       | fusiontesteremail2@gmail.com | lozinka1 | razlicita      | Lozinke moraju biti iste                            |
	| korime!"#$%&/ | fusiontesteremail2@gmail.com | lozinka1 | lozinka1       | Korisničko ime može sadržavati samo slova i brojeve |
	| korime2       | fusiontesteremail2gmail.com  | lozinka1 | lozinka1       | Mail mora biti u formatu naziv@server.domena         |
	| korime2       | fusiontesteremail2@gmailcom  | lozinka1 | lozinka1       | Mail mora biti u formatu naziv@server.domena         |
	| korime2       | fusiontesteremail2@gmail_com | lozinka1 | lozinka1       | Mail mora biti u formatu naziv@server.domena         |
	| korime2       | fusiontesteremail2@gmail.com | loz      | loz            | Lozinka mora sadržavati barem 8 znakova             |


@failedConfirmationCode
Scenario: Failed confirmation code
	Given I am on the confirmation code window
	When I input confirmation code <confirmationCode>
	Then I should see Kod nije ispravan error message on the confirmation code window

	Examples: 
	| confirmationCode |
	|                  |
	| WrongCode        |