CREATE TABLE [dbo].[Debit]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [ExpenseId] INT NOT NULL, 
    [SubExpenseId] INT NOT NULL, 
    [Amount] FLOAT NOT NULL, 
    [Description] NVARCHAR(50) NULL, 
    [CreatedDate] DATETIME NOT NULL, 
    CONSTRAINT [FK_Debit_Expense] FOREIGN KEY ([ExpenseId]) REFERENCES [MExpense]([Id]),
    CONSTRAINT [FK_Debit_SubExpense] FOREIGN KEY ([SubExpenseId]) REFERENCES [MSubExpense]([Id])
)
