CREATE TABLE [dbo].[Saving]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY, 
    [Amount] FLOAT NOT NULL, 
    [Description] NVARCHAR(50) NULL, 
    [CreatedDate] DATE NOT NULL, 
    [InvestmentId] INT NOT NULL, 
    [InvestmentTypeId] INT NOT NULL, 
    CONSTRAINT [FK_Saving_Investment] FOREIGN KEY ([InvestmentId]) REFERENCES [MInvestment]([Id]), 
    CONSTRAINT [FK_Saving_InvestmentType] FOREIGN KEY ([InvestmentTypeId]) REFERENCES [MInvestmentType]([Id])
)
