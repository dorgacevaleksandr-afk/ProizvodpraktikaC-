SELECT book_id, title, price, purchase_date
FROM books
WHERE price > 900
ORDER BY price DESC, title ASC;

DELETE FROM reading_sessions
WHERE session_id = 3;

UPDATE books
SET price = 750.00
WHERE title = '1984';

SELECT a.last_name AS Автор,
       COUNT(b.book_id) AS КоличествоКниг,
       ROUND(AVG(b.price), 2) AS СредняяЦена
FROM authors a
LEFT JOIN books b ON a.author_id = b.author_id
GROUP BY a.last_name
ORDER BY КоличествоКниг DESC;

SELECT b.title AS Книга, p.publisher_name AS Издательство
FROM books b
INNER JOIN book_publishers bp ON b.book_id = bp.book_id
INNER JOIN publishers p ON bp.publisher_id = p.publisher_id
ORDER BY b.title;

SELECT a.last_name AS Автор, b.title AS Книга
FROM authors a
LEFT JOIN books b ON a.author_id = b.author_id
ORDER BY a.last_name;

SELECT b.title AS Книга, a.last_name AS Автор
FROM authors a
RIGHT JOIN books b ON a.author_id = b.author_id
ORDER BY b.title;