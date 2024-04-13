Feature: WritingProgressComments

As a user
I want to be able to write progress comments regarding my tasks

Background: 		
		Given I have logged in using my KorisnikSaZadacima username and Password123 password 
		And I am on the details screen of a task assigned to me

@AddingAProgressComment
Scenario: Adding a progress comment
	When I input <text> into the comment textbox
	And I click the button for commenting
	Then the number of comments should be increased by <n>
	Examples: 
	| text | n |
	| Text | 1 |
	|      | 0 |
