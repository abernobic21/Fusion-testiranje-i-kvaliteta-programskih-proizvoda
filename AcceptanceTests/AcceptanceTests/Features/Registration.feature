Feature: Registration

A short summary of the feature

@takenCredentials
Scenario: Taken credentials
	Given Im on the registration window
	When I input username <username>
	And I input email <email>
	And I input password
	And I input repeatPassword
	And I click registration button
	Then I should see Korisničko ime ili email već postoje error message

	Examples: 
	| username | email                        |
	| korime1  | fusiontesteremail2@gmail.com |
	| korime2  | fusiontesteremail1@gmail.com |