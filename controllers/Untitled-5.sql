
declare @Amount decimal(18,2);
set @Amount = 1000;


update Accounts
set Balance = Balance + @Amount
where account_id  = 5001;


