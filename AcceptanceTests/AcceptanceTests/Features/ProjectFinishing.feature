@ProjectFinishingFeature
Feature: ProjectFinishing

As I project leader
I want to finish my projects

Background: 
	Given I have logged in using my usertest username and 123 password 
	And I am on My Projects window
	
@FinishingConfirmationBoxVisibility
Scenario: Project Finishing confiramtion box visibility
	Given I am leading a project
	When I select the project
	And I click Open project button
	And I click Finish project button
	Then I should see a confirmation window for finishing a project

@ConfirmFinishing
Scenario: Confirm finishing a project
	Given I am leading a project
	When I select the project
	And I click Open project button
	And I click Finish project button
	And I click option Yes
	Then I should see the My projects window
	And the project should not exist in the data grid

@CancelFinishing
Scenario: Cancel finishing a project
	Given I am leading a project
	When I select the project
	And I click Open project button
	And I click Finish project button
	And I click option No
	Then I should be back on the Project details window

@FinishedProjects
Scenario: My finished projects window display
	When I click My finished projects button
	Then I should see a data grid that contains my finished projects

@FinishedProjectDetails
Scenario: Finished project window display
	When I click My finished projects button
	And I select the finished project
	And I click Open finished project button
	Then I should see Finished project details window

@FinishedProjectsCount
Scenario: Number of finished projects
	Given I know how many finished projects I have
	And I am leading a project
	When I select the project
	And I click Open project button
	And I click Finish project button
	And I click option Yes
	And I click My finished projects button
	Then I should have one more finished project 

