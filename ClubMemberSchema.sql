-- Schema for ClubMember table
-- PK_ClubMember PRIMARY KEY constraint
CREATE TABLE ClubMember (
	ID INT NOT NULL,
	StudentId BIGINT NOT NULL,
	FirstName VARCHAR(50) NOT NULL,
	MiddleName VARCHAR(50) NULL,
	LastName VARCHAR(50) NOT NULL,
	Age INT NOT NULL,
	Gender VARCHAR(20) NOT NULL,
	Program VARCHAR(50) NOT NULL,
	CONSTRAINT PK_ClubMember PRIMARY KEY (ID)
);