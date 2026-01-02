CREATE TABLE [dbo].[Credit]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [Amount] FLOAT NOT NULL, 
    [Description] NVARCHAR(50) NULL, 
    [CreatedDate] NVARCHAR(50) NULL, 
    [IncomeId] INT NOT NULL, 
    [SubIncomeId] INT NOT NULL, 
    CONSTRAINT [FK_Credit_Income] FOREIGN KEY ([IncomeId]) REFERENCES [MIncome]([Id]), 
    CONSTRAINT [FK_Credit_SubIncome] FOREIGN KEY ([SubIncomeId]) REFERENCES [MSubIncome]([Id])
)
