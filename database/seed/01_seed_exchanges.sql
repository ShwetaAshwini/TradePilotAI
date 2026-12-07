IF NOT EXISTS (SELECT 1 FROM Exchanges WHERE Code = 'NSE')
    INSERT INTO Exchanges (Id, Code, Name, CountryCode, CurrencyCode, TimeZoneId)
    VALUES (NEWID(), 'NSE', 'National Stock Exchange of India', 'IN', 'INR', 'Asia/Kolkata');

IF NOT EXISTS (SELECT 1 FROM Exchanges WHERE Code = 'BSE')
    INSERT INTO Exchanges (Id, Code, Name, CountryCode, CurrencyCode, TimeZoneId)
    VALUES (NEWID(), 'BSE', 'Bombay Stock Exchange', 'IN', 'INR', 'Asia/Kolkata');

IF NOT EXISTS (SELECT 1 FROM Exchanges WHERE Code = 'NYSE')
    INSERT INTO Exchanges (Id, Code, Name, CountryCode, CurrencyCode, TimeZoneId)
    VALUES (NEWID(), 'NYSE', 'New York Stock Exchange', 'US', 'USD', 'America/New_York');

IF NOT EXISTS (SELECT 1 FROM Exchanges WHERE Code = 'NASDAQ')
    INSERT INTO Exchanges (Id, Code, Name, CountryCode, CurrencyCode, TimeZoneId)
    VALUES (NEWID(), 'NASDAQ', 'NASDAQ', 'US', 'USD', 'America/New_York');
