Feature: FeatureContextDemo

A short summary of the feature
Background: User already logged in
  Given the user is on the login page for featureContext
  When the user enters the valid credentials for featureContext
  And click the login button for featureContext
  Then they should be redirected into dashboard page for featureContext


@tag1
Scenario: Create a Support Ticket
	Given the user navigates to Support ticket form
	When the user enters the valid inputs "<Name>" ,"<Email>","<Subject>","<Message>" and submit the support ticket form
	Then the respective Tracking ID should be generated and stored 
	Examples: 
	| Name | Email          | Subject            | Message               |
	| karan | karan@gmail.com | Request for UI Bug | Kindly fix the UI bug |


	Scenario:Using a TrackID search for supportTicket
	Given the user navigates to tickets webpage
	When the user enter the respective Tracking ID in the Search bar
	Then the Support ticket details should be display correctly  
