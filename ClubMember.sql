-- Schema for ClubMember table
CREATE TABLE ClubMember (
	ID INT PRIMARY KEY,
	StudentId BIGINT NOT NULL,
	FirstName VARCHAR(50) NOT NULL,
	MiddleName VARCHAR(50),
	LastName VARCHAR(50) NOT NULL,
	Age INT NOT NULL,
	Gender VARCHAR(20),
	Program VARCHAR(50)
);