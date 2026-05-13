-- init.sql
-- PostgreSQL database schema

CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL
);

CREATE TABLE IF NOT EXISTS students (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    age INT NOT NULL
);

CREATE TABLE IF NOT EXISTS teachers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    age INT NOT NULL
);

-- Sample data
INSERT INTO users (username, password)
VALUES 
('admin', 'admin123'),
('naveen', 'password123');

INSERT INTO students (name, age)
VALUES 
('John Doe', 20),
('Jane Smith', 21),
('Mike Johnson', 19);

INSERT INTO teachers (name, age)
VALUES 
('Dr. Alice Brown', 45),
('Prof. Bob Wilson', 52),
('Ms. Carol Davis', 38);