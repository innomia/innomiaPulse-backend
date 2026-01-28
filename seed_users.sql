-- Create an Admin User (Password: Admin123!)
-- Requires UUID extension (usually enabled by default in recent PG versions, or via migration)

-- Insert User
INSERT INTO "Users" ("Id", "Email", "FullName", "Role", "PasswordHash")
VALUES (
    'a1b2c3d4-e5f6-4a5b-8c9d-1e2f3a4b5c6d', 
    'admin@innomia.com', 
    'Admin User', 
    'Admin',
    -- This is a placeholder hash. In a real scenario, you'd need the actual BCrypt hash.
    -- For development purposes, if your Register logic uses BCrypt, you should register via API.
    -- However, to force-insert:
    '$2a$11$Z1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1.1' 
);
