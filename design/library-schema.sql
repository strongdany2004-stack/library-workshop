PRAGMA foreign_keys = ON;

CREATE TABLE publisher (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL UNIQUE
);
CREATE TABLE book (
    id INTEGER PRIMARY KEY,
    title TEXT NOT NULL,
    isbn TEXT NOT NULL UNIQUE,
    publication_year INTEGER,
    publisher_id INTEGER REFERENCES publisher(id)
);
CREATE TABLE author (
    id INTEGER PRIMARY KEY,
    full_name TEXT NOT NULL
);
CREATE TABLE book_author (
    book_id INTEGER NOT NULL REFERENCES book(id),
    author_id INTEGER NOT NULL REFERENCES author(id),
    PRIMARY KEY (book_id, author_id)
);
CREATE TABLE genre (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL UNIQUE
);
CREATE TABLE book_genre (
    book_id INTEGER NOT NULL REFERENCES book(id),
    genre_id INTEGER NOT NULL REFERENCES genre(id),
    PRIMARY KEY (book_id, genre_id)
);
CREATE TABLE branch (
    id INTEGER PRIMARY KEY,
    name TEXT NOT NULL,
    address TEXT NOT NULL
);
CREATE TABLE copy (
    id INTEGER PRIMARY KEY,
    book_id INTEGER NOT NULL REFERENCES book(id),
    branch_id INTEGER NOT NULL REFERENCES branch(id),
    barcode TEXT NOT NULL UNIQUE
);
CREATE TABLE reader (
    id INTEGER PRIMARY KEY,
    card_number TEXT NOT NULL UNIQUE,
    full_name TEXT NOT NULL,
    category TEXT NOT NULL CHECK (category IN ('General', 'Student'))
);
CREATE TABLE loan (
    id INTEGER PRIMARY KEY,
    reader_id INTEGER NOT NULL REFERENCES reader(id),
    copy_id INTEGER NOT NULL REFERENCES copy(id),
    issued_on TEXT NOT NULL,
    due_on TEXT NOT NULL CHECK (due_on >= issued_on),
    returned_on TEXT CHECK (returned_on IS NULL OR returned_on >= issued_on)
);
CREATE UNIQUE INDEX one_active_loan_per_copy ON loan(copy_id) WHERE returned_on IS NULL;
CREATE TABLE reservation (
    id INTEGER PRIMARY KEY,
    reader_id INTEGER NOT NULL REFERENCES reader(id),
    book_id INTEGER NOT NULL REFERENCES book(id),
    created_on TEXT NOT NULL,
    status TEXT NOT NULL CHECK (status IN ('Open', 'Fulfilled', 'Cancelled'))
);
CREATE TABLE fine (
    id INTEGER PRIMARY KEY,
    loan_id INTEGER NOT NULL UNIQUE REFERENCES loan(id),
    amount_cents INTEGER NOT NULL CHECK (amount_cents > 0),
    paid_on TEXT
);
