Feature: WritingProgressComments

As a user
I want to be able to write progress comments regarding my tasks

Background:
		Given  there is a task assigned to me
		Given I have logged in using my ClanProjekta username and Password123 password  
		And I am on the details screen of the task 

@AddingAProgressComment
Scenario: Adding a progress comment
	Given the task is in progress
	When I input <text> into the comment textbox
	And I click the button for commenting
	Then the number of comments should be <n>
	Examples: 
	| text | n |
	| Text | 1 |
	|      | 0 |
