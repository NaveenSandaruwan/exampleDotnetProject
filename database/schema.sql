-- init.sql
-- PostgreSQL database schema

CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL
);

-- Sample data
INSERT INTO users (username, password)
VALUES 
('admin', 'admin123'),
('naveen', 'password123');