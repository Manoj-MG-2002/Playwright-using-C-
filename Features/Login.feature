Feature: Login

A short summary of the feature
Background: Successful login with valid credentials
Given the user is on the login page 
	When the user enters the valid credentials
	And click the login button
	Then they should be redirected into dashboard page

	Scenario: Successfully add the new user with valid userDetails
	Given the user navigates to Customers tab in LeftSideMenu
	When  the user clicks the New Customer button and enter valid details "<Name>" and "<Email>" and Click Create user
	Then verify that the added customer is displayed in the list
	
	Examples: 
	| Name | Email              | 
	| Zoro | zoro2002@gmail.com | 

	Scenario:Successfully update the exisiting user details using edit option in the user list
	Given the user add the userDetails "<Name>" and "<Email>" using Add User button
	When the user clicks the edit option for specific userDetails "<Name>" and "<Email>" 
	Then the Edit form will appear with existing user details
	And after updating the changes ,user details should reflect with correct changes "<Name>" to "<NewName>" and "<Email>" to "<NewMail>"  in the userList
	Examples: 
	| Name  | Email           | NewName    | NewMail            |
	| kevin | kevin@gmail.com | kevinkumar | kevinkumar@gmail.com |


	Scenario:Successfully delete the exisiting user details using delete option in the user list
	Given the user add the userDetails "<Name>" and "<Email>" using Add User button for deleting purpose
	When the user clicks the delete option for specific userDetails "<Name>" and "<Email>"
	Then the User details will be successfully deleted
	Examples: 
	| Name | Email          |
	| carl | carl@gmail.com |

	Scenario:Successful download and upload file
	Given the user navigates to Import Customers page 
	When the user clicks the downloadable hyperlink 
	Then the file should be downloaded

	Scenario:Successful Creation of New Ticket
	Given the user navigates to dashboard and click the Create Ticket button and navigates to ticket insertion page
	When the user insert a ticket with valid inputs "<Name>","<Email>" "<FollowerName>","<FollowerEmail>","<Subject>","<Message>","<DueDate>" and submit the ticket
	Then the ticket should be successfully submitted
	Examples:
	| Name | Email          | FollowerName | FollowerEmail | Subject   | Message                      | DueDate    |
	| julyy | julyy@gmail.com | zoobitaaaah        | zoobitaaaah@gmail.com | test Demo | Successfully ticket creation | 5 |











