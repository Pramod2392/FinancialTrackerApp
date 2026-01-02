CREATE TABLE [dbo].[MSubIncome]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [Name] NVARCHAR(50) NOT NULL, 
    [IncomeId] INT NOT NULL, 
    CONSTRAINT [FK_SubIncome_Income] FOREIGN KEY ([IncomeId]) REFERENCES [MIncome]([Id])
)
