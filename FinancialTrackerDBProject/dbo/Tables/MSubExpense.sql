CREATE TABLE [dbo].[MSubExpense]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [Name] NVARCHAR(50) NOT NULL, 
    [ExpenseId] INT NOT NULL, 
    CONSTRAINT [FK_SubExpense_Expense] FOREIGN KEY ([ExpenseId]) REFERENCES [dbo].[MExpense]([Id])
)
