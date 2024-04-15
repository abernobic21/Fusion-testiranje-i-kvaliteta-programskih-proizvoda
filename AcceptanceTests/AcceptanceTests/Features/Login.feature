Feature: Login

As a user
I want to be able to log into the application
So that I can use all its functionalities

Background:
	Given I am on the login form


@failedLogin
Scenario: Failed login
	When I enter username <username>
	And I enter password <password>
	And I click Login button
	Then I should see <error> error message

Examples:
	| username         | password | error                            |
	|                  |          | Oba polja moraju biti popunjena. |
	|                  | lozinka  | Oba polja moraju biti popunjena. |
	| tester           |          | Oba polja moraju biti popunjena. |
	| testar           | tester   | Pogrešni podaci                  |
	| testar@gmail.com | tester   | Pogrešni podaci                  |
	| tester           | lozinka  | Pogrešni podaci                  |


@successfulLogin
Scenario: Successful login
	When I enter username <username>
	And I enter password <password>
	And I click Login button
	Then I should be redirected to the main application form

Examples:
	| username               | password |
	| tester                 | tester   |
	| sokoseb859@kravifz.com | tester   |
