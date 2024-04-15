Feature: GraphicDisplayOfData

As a user
I want to be able to see a graphical display of task completion and project costs

Background:
	Given I have logged in using my tester username and tester password
	And I am on a Project details screen


@statisticsFormDisplay
Scenario: Statistics Form Display
	When I click Statistics button
	Then I should see the statistics form
