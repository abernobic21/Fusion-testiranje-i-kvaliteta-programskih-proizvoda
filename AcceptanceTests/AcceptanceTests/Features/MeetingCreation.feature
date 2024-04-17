Feature: MeetingCreation

As an user
I want to be able to see my future and finished meetings
So that I can plan and organise my time

Background:
	Given I have logged in using my tester username and tester password
	And I am on a Project details screen
	And I click on Meetings button
	
@CreateMeetingWindow
Scenario: Meeting Creation window display
	When I click Add meeting button
	Then I should see the Meeting Creation window


@FailedMeetingCreation
Scenario Outline: Invalid meeting details
	When I click Add meeting button
	And I enter parameters: meeting name <txtMeetingName>, start time <PART_TextBox>, description <txtMeetingDescription>
	And I select attendees <ltvAttendees>
	And I click Add meeting button
	Then I should see an <error> exception message
Examples:
	| txtMeetingName | PART_TextBox | txtMeetingDescription | ltvAttendees | error                                                                     |
	|                | 16.12.2024.   | opis                  | *            | Niste unijeli sve potrebne podatke!                                       |
	| neispravan1    |              | opis                  | *            | Niste unijeli sve potrebne podatke!                                       |
	| a              | 16.12.2024.   | opis                  | *            | Prekratki nayiv sastanka. Nayiv bi trebao biti informativan.              |
	| neispravan2    | 16.12.2024.   | opis                  |              | Niste pozvali niti jednog člana projekta!                                 |
	| neispravan3    | 16.12.2024.   | opis                  | tester       | Na sastanak ne možete poyvati samo sebe. Odaberite barem još jednu osobu. |


@SuccessfulMeetingCreation
Scenario: Correct meeting details
	When I click Add meeting button
	And I enter parameters: meeting name ispravan, start time 16.12.2024., description opis
	And I select attendees *
	And I click Add meeting button
	Then I should see the Meetings window
	And the created meeting should be visible in the data grid
              






