-- Login accounts, roles and lockout state.
-- Dates/times are stored as TEXT in ISO form: 'yyyy-MM-dd HH:mm:ss' (see Db.P).
CREATE TABLE IF NOT EXISTS Users
(
    UserId         INTEGER PRIMARY KEY AUTOINCREMENT,
    Username       TEXT    NOT NULL,
    Email          TEXT    NOT NULL,
    FullName       TEXT    NOT NULL,
    PasswordHash   TEXT    NOT NULL,
    Role           TEXT    NOT NULL CONSTRAINT ck_Users_Role CHECK (Role IN ('Administrator','StoreManager','Cashier','InventoryStaff')),
    IsActive       INTEGER NOT NULL DEFAULT 1 CONSTRAINT ck_Users_IsActive CHECK (IsActive IN (0,1)),
    FailedAttempts INTEGER NOT NULL DEFAULT 0,
    LockoutEnd     TEXT    NULL,
    LastLoginAt    TEXT    NULL,
    CreatedAt      TEXT    NOT NULL DEFAULT (datetime('now','localtime')),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
