/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
IF (SELECT COUNT(*) FROM dbo.[MExpense]) = 0
BEGIN
    INSERT INTO dbo.[MExpense] (Id,Name) VALUES 
    (1,'Groceries'),
    (2,'Automobile'),
    (3,'Food'),
    (4,'Dairy'),
    (5,'Shopping'),
    (6,'Bills'),
    (7,'EMIs'),
    (8,'Tax'),
    (9,'Insurance'),
    (10,'Travel'),
    (11,'Medicals'),
    (12,'Entertainment'),
    (13,'Career');
END

IF (SELECT COUNT(*) FROM dbo.[MSubExpense]) = 0
BEGIN
    INSERT INTO dbo.[MSubExpense] (Name,ExpenseId) VALUES
    ('DMART',1),
    ('Royal Mart',1),
    ('Halli Thota',1),
    ('Hasiru Thota',1),
    ('Insta Mart',1),
    ('Others',1),

    ('Petrol',2),
    ('Service',2),
    ('Repair',2),
    ('Pollution Test',2),
    ('Blow',2),
    ('Others',2),

    ('Chats',3),
    ('Breakfast',3),
    ('Lunch',3),
    ('Dinner',3),
    ('Snack',3),
    ('Coffee',3),
    ('Others',3),
    
    ('Milk',4),
    ('Curd',4),
    ('Paneer',4),
    ('Butter Milk',4),
    ('Others',4),
    
    ('Clothing',5),
    ('Ornaments',5),
    ('Beauty Products',5),
    ('Foot Wear',5),
    ('Accessories',5),
    ('Others',5),
    
    ('Electricity',6),
    ('Water',6),
    ('Azure',6),
    ('Wifi',6),
    ('OTT Subscriptions',6),
    ('Google Subscription',6),
    ('You Tube Subscriptions',6),
    ('Mobile Recharge',6),
    ('Others',6),
    
    ('Home Loans',7),
    ('Vehicle Loans',7),
    ('Personnel Loans',7),
    ('Others',7),

    ('Income tax',8),
    ('Property tax',8),

    ('Medical',9),
    ('Life',9),
    ('Vehicle',9),

    ('Bus',10),
    ('Train',10),
    ('Flight',10),
    ('Auto',10),
    ('Cab',10),
    ('Lodge',10),
    ('Others',10),


    ('Medicines',11),
    ('Doctor Consultation',11),
    ('Health Checkup',11),
    ('Others',11),

    ('Movies',12),
    ('Games',12),
    ('Playo',12),
    ('Others',12),

    ('Courses',13),
    ('Certifications',13),
    ('Workshops',13),
    ('Others',13);
END


IF (SELECT COUNT(*) FROM dbo.[MIncome]) = 0
BEGIN
    INSERT INTO dbo.[MIncome] (Id,Name) VALUES
    (1,'Salary'),
    (2,'Business'),
    (3,'Investments'),
    (4,'Freelancing'),
    (5,'Gifts'),
    (6,'Others');
END

IF (SELECT COUNT(*) FROM dbo.[MSubIncome]) = 0
BEGIN
    INSERT INTO dbo.[MSubIncome] (Name,IncomeId) VALUES
    ('Monthly Salary',1),
    ('Annual Bonus',1),
    ('Reimbursements',1),
    ('Others',1),

    ('Product Sales',2),
    ('Service Charges',2),
    ('Others',2),

    ('Dividends',3),
    ('Interest',3),
    ('Capital Gains',3),
    ('Rent',3),
    ('Others',3),

    ('Project Work',4),
    ('Consulting',4),
    ('Others',4),

    ('Cash Gifts',5),
    ('Non-Cash Gifts',5),

    ('Miscellaneous',6);
END

IF (SELECT COUNT(*) FROM dbo.[MInvestment]) = 0
BEGIN
    INSERT INTO dbo.[MInvestment](Id,Name) VALUES
    (1,'Emergency Fund'),
    (2,'Retirement Fund'),
    (3,'Travel Fund'),
    (4,'Health Fund'),
    (5,'Education Fund'),
    (6,'Home Purchase Fund'),
    (7,'Car Purchase Fund'),
    (8,'Wedding Fund'),
    (9,'Others');
END

IF (SELECT COUNT(*) FROM dbo.[MInvestmentType]) = 0
BEGIN
    INSERT INTO dbo.[MInvestmentType](Name) VALUES
    ('Fixed Deposit'),
    ('Recurring Deposit'),
    ('Mutual Funds'),
    ('Stocks'),
    ('Bonds'),
    ('Real Estate'),
    ('Gold'),
    ('Cryptocurrency'),
    ('NPS'),
    ('EPF'),
    ('Others');
END