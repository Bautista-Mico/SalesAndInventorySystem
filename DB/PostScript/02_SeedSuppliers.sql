-- Suppliers. INSERT OR IGNORE relies on UQ_Suppliers_Name, so this script is
-- safe to run on every start.
INSERT OR IGNORE INTO Suppliers (Name, ContactInfo) VALUES
    ('Rex Book Supply',        'Maria Cruz - 0917 000 0001 - orders@rexbooks.example'),
    ('Uniform Hub Trading',    'Jose Reyes - 0917 000 0002 - sales@uniformhub.example'),
    ('Metro Office Depot',     'Ana Lim - 0917 000 0003 - b2b@metrooffice.example');
