CREATE TABLE Account (
    id REAL,
    name TEXT,
    balance REAL,
);
CREATE TABLE Transaction (
    id REAL,
    accountId REAL,
    amount REAL,
    type TEXT,
);