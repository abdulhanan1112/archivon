-- Books table and starting catalogue for Archivon.
-- Safe to run more than once: existing books are kept.

CREATE TABLE IF NOT EXISTS books (
    id              SERIAL PRIMARY KEY,
    title           VARCHAR(200)   NOT NULL,
    author          VARCHAR(150)   NOT NULL,
    description     TEXT           NOT NULL DEFAULT '',
    price           NUMERIC(10, 2) NOT NULL CHECK (price >= 0),
    cover_image_url TEXT,
    is_available    BOOLEAN        NOT NULL DEFAULT TRUE,
    created_at      TIMESTAMP      NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Add sample books only when the table is empty.
INSERT INTO books (title, author, description, price)
SELECT title, author, description, price
FROM (VALUES
    ('The Pragmatic Programmer', 'Andrew Hunt', 'Practical advice for becoming a better software developer.', 2999.00),
    ('Clean Code', 'Robert C. Martin', 'A handbook of agile software craftsmanship.', 2450.00),
    ('Introduction to Algorithms', 'Thomas H. Cormen', 'A complete guide to algorithms and data structures.', 3500.00),
    ('Design Patterns', 'Erich Gamma', 'Reusable solutions to common object-oriented design problems.', 2775.00),
    ('Pride and Prejudice', 'Jane Austen', 'Elizabeth Bennet and Mr. Darcy overcome first impressions.', 950.00),
    ('Frankenstein', 'Mary Shelley', 'A young scientist creates life and faces the consequences.', 850.00),
    ('The Great Gatsby', 'F. Scott Fitzgerald', 'Wealth, love and illusion in the summer of 1922.', 1100.00),
    ('Dracula', 'Bram Stoker', 'The classic Gothic novel told through letters and diaries.', 1050.00),
    ('The Adventures of Sherlock Holmes', 'Arthur Conan Doyle', 'Twelve cases solved by the famous Baker Street detective.', 1250.00),
    ('Jane Eyre', 'Charlotte Brontë', 'An orphaned governess finds independence and love.', 990.00),
    ('The Time Machine', 'H. G. Wells', 'An inventor travels to the distant future of humanity.', 780.00),
    ('The Picture of Dorian Gray', 'Oscar Wilde', 'A portrait ages while its subject stays forever young.', 890.00)
) AS sample (title, author, description, price)
WHERE NOT EXISTS (SELECT 1 FROM books);

-- Point every known title at its local cover in wwwroot/images/books.
UPDATE books
SET cover_image_url = '/images/books/' || covers.file_name
FROM (VALUES
    ('The Pragmatic Programmer', 'the-pragmatic-programmer.svg'),
    ('Clean Code', 'clean-code.svg'),
    ('Introduction to Algorithms', 'introduction-to-algorithms.svg'),
    ('Design Patterns', 'design-patterns.svg'),
    ('Pride and Prejudice', 'pride-and-prejudice.jpg'),
    ('Frankenstein', 'frankenstein.jpg'),
    ('The Great Gatsby', 'the-great-gatsby.jpg'),
    ('Dracula', 'dracula.jpg'),
    ('The Adventures of Sherlock Holmes', 'the-adventures-of-sherlock-holmes.jpg'),
    ('Jane Eyre', 'jane-eyre.jpg'),
    ('The Time Machine', 'the-time-machine.jpg'),
    ('The Picture of Dorian Gray', 'the-picture-of-dorian-gray.jpg')
) AS covers (title, file_name)
WHERE LOWER(TRIM(books.title)) = LOWER(covers.title);

-- Any title listed here still needs its own cover image.
SELECT id, title, cover_image_url
FROM books
WHERE cover_image_url IS NULL OR cover_image_url NOT LIKE '/images/books/%';
