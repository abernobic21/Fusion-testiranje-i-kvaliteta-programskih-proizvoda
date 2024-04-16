Feature: MeetingDetails

As an user
I want to be able to see details of my meetings
So that I can edit them and mark as finished

Background:
	Given I have logged in using my testerDetalja username and tester password
	And I am on a Project details screen
	And I click on Meetings button
	And I have one created meeting 
	When I select one of the future meetings
	And I click on Meeting details button


@MeetingDetailsWindow
Scenario: Meeting Details window display
	Then I should see the Meeting Details window

@SuccessfullMeetingEdit
Scenario: Successfull Meeting Edit
	When I write <description> in meeting description field
	And I write <record> to meeting record field
	And I save the changes
	And I select one of the future meetings
	And I click on Meeting details button
	Then the meeting should be successfully edited

Examples:
	| description | record                              |
	| ssssss      |                                     |
	| ssssss      | Zapoceo sastanak.                   |
	|             | Zapoceo sastanak.                   |
	|             | Na sastanku su donesene tri odluke. |
	|             |                                     |

@SuccessfullAttendanceRecord
Scenario: Successful Member Attendance Recording
	When I select attendees *
	And I save the changes
	And I select one of the future meetings
	And I click on Meeting details button
	Then the attendance should be successfully recorded


@SuccessfullMeetingEnd
Scenario: Successfully Ending a Meeting
	When I fill out meeting record field
	And I select attendees *
	And I click on End Meeting button
	Then the meeting should be moved to the finished meetings data grid

@FailedMeetingEnd
Scenario: Failed to end a Meeting
	When I click on End Meeting button
	Then I should see Najprije ispunite podatke warning

