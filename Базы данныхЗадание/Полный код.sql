CREATE TABLE authors (
    author_id   UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    first_name  VARCHAR(50) NOT NULL,
    last_name   VARCHAR(50) NOT NULL,
    birth_date  DATE,
    is_alive    BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE publishers (
    publisher_id   SERIAL PRIMARY KEY,
    publisher_name VARCHAR(100) NOT NULL
);

CREATE TABLE books (
    book_id       SERIAL PRIMARY KEY,
    title         VARCHAR(200) NOT NULL,
    price         NUMERIC(10,2) NOT NULL DEFAULT 0,
    purchase_date TIMESTAMP NOT NULL DEFAULT NOW(),
    is_read       BOOLEAN NOT NULL DEFAULT FALSE,
    author_id     UUID NOT NULL REFERENCES authors(author_id)
);

CREATE TABLE book_publishers (
    book_id      INT NOT NULL REFERENCES books(book_id) ON DELETE CASCADE,
    publisher_id INT NOT NULL REFERENCES publishers(publisher_id) ON DELETE CASCADE,
    PRIMARY KEY (book_id, publisher_id)
);

CREATE TABLE reading_sessions (
    session_id   SERIAL PRIMARY KEY,
    book_id      INT NOT NULL REFERENCES books(book_id) ON DELETE CASCADE,
    session_date TIMESTAMP NOT NULL DEFAULT NOW(),
    pages_read   INT NOT NULL
);

INSERT INTO authors (first_name, last_name, birth_date, is_alive) VALUES
('Лев', 'Толстой', '1828-09-09', FALSE),
('Джордж', 'Оруэлл', '1903-06-25', FALSE),
('Стивен', 'Кинг', '1947-09-21', TRUE),
('Джоан', 'Роулинг', '1965-07-31', TRUE);

INSERT INTO publishers (publisher_name) VALUES
('АСТ'), ('Эксмо'), ('Азбука'), ('Bloomsbury');

INSERT INTO books (title, price, purchase_date, is_read, author_id) VALUES
('Война и мир', 1500.00, '2022-01-10 12:00:00', TRUE, 
    (SELECT author_id FROM authors WHERE last_name = 'Толстой')),
('1984', 800.00, '2023-03-15 15:30:00', TRUE, 
    (SELECT author_id FROM authors WHERE last_name = 'Оруэлл')),
('Оно', 1200.00, '2023-05-20 10:00:00', FALSE, 
    (SELECT author_id FROM authors WHERE last_name = 'Кинг')),
('Гарри Поттер и философский камень', 950.00, '2023-08-01 19:00:00', TRUE, 
    (SELECT author_id FROM authors WHERE last_name = 'Роулинг'));

INSERT INTO book_publishers (book_id, publisher_id) VALUES
(1, 1), (1, 2), (2, 1), (3, 3), (4, 4);

INSERT INTO reading_sessions (book_id, session_date, pages_read) VALUES
(1, '2022-01-11 20:00:00', 50),
(1, '2022-01-12 21:00:00', 30),
(2, '2023-03-16 18:00:00', 100),
(4, '2023-08-02 22:00:00', 40),
(4, '2023-08-03 21:00:00', 60);

CREATE UNIQUE INDEX ux_books_title ON books(title);