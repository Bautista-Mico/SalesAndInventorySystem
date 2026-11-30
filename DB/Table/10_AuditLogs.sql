-- Audit trail. UserId is intentionally not a foreign key: entries can outlive
-- the user they refer to.
CREATE TABLE IF NOT EXISTS AuditLogs
(
    AuditId   INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId    INTEGER NULL,
    Action    TEXT NOT NULL,
    Details   TEXT NULL,
    CreatedAt TEXT NOT NULL DEFAULT (datetime('now','localtime'))
);
