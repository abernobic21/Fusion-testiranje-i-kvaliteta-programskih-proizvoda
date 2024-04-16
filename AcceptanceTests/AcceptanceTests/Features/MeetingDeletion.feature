Feature: MeetingDeletion

As an user
I want to be able to delete created meetings

Background: 
	Given I have logged in using my hp username and tester password
	And I am on a Project details screen
	And I click on Meetings button

@successfullMeetingDeletion
Scenario: Successfull Meeting Deletion
	Given I have one created meeting
	When I select one of the future meetings
	And I click Delete meeting button
	Then the selected meeting should be removed from data grid

@failedMeetingDeletion
Scenario: Failed Meeting Deletion
	When I select one of the finished meetings
	And I click Delete meeting button
	Then data grid with finished meetings should stay the same
