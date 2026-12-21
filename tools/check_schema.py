"""Integrity checks for the design schema. No persistent database is created."""
from pathlib import Path
import sqlite3

def reject(db, statement, error):
    try:
        db.execute(statement)
    except sqlite3.IntegrityError as exc:
        if error not in str(exc):
            raise
        return
    raise AssertionError(f"Expected constraint violation: {statement}")

def run(db):
    ddl = Path(__file__).resolve().parents[1] / 'design' / 'library-schema.sql'
    db.executescript(ddl.read_text(encoding="utf-8"))
    tables = db.execute("SELECT COUNT(*) FROM sqlite_master WHERE type='table'").fetchone()[0]
    assert tables == 12
    db.executescript("""
        INSERT INTO publisher VALUES (1, 'Workshop Press');
        INSERT INTO author VALUES (1, 'A. Reader');
        INSERT INTO book VALUES (1, 'Library systems', '9780306406157', 2026, 1);
        INSERT INTO book_author VALUES (1, 1);
        INSERT INTO genre VALUES (1, 'Science');
        INSERT INTO book_genre VALUES (1, 1);
        INSERT INTO branch VALUES (1, 'Central', 'Building A');
        INSERT INTO copy VALUES (1, 1, 1, 'C-001'), (2, 1, 1, 'C-002');
        INSERT INTO reader VALUES (1, 'R-01', 'Reader A', 'General'),
                                  (2, 'R-02', 'Reader B', 'Student');
        INSERT INTO reservation VALUES (1, 1, 1, '2026-12-01', 'Open');
        INSERT INTO loan VALUES (1, 1, 1, '2026-12-01', '2026-12-15', NULL);
        UPDATE reservation SET status='Fulfilled' WHERE id=1;
    """)
    reject(db,"INSERT INTO copy VALUES (3, 98, 1, 'C-003')","FOREIGN KEY")
    reject(db,"INSERT INTO copy VALUES (3, 1, 1, 'C-002')","UNIQUE")
    reject(db,"INSERT INTO book_author VALUES (1, 1)","UNIQUE")
    reject(db,"INSERT INTO loan VALUES (2, 2, 1, '2026-12-02', '2026-12-23', NULL)","UNIQUE")
    reject(db,"INSERT INTO loan VALUES (2, 2, 2, '2026-12-02', '2026-12-01', NULL)","CHECK")
    db.execute("UPDATE loan SET returned_on='2026-12-17' WHERE id=1")
    db.execute("INSERT INTO fine VALUES (1, 1, 2000, NULL)")
    reject(db,"INSERT INTO fine VALUES (2, 1, 1000, NULL)","UNIQUE")
    db.execute("INSERT INTO loan VALUES (2, 2, 1, '2026-12-18','2027-01-08', NULL)")
    assert db.execute('SELECT COUNT(*) FROM loan WHERE copy_id=1 AND returned_on IS NULL').fetchone()[0]==1
    assert db.execute('PRAGMA foreign_key_check').fetchall()==[]
    print("OK: 12 tables, 6 invalid operations rejected, returned copy reissued, 0 foreign key violations.")

if __name__ == "__main__":
    with sqlite3.connect(':memory:') as db:
        run(db)
