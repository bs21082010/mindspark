"""Setup script: tests DB connection, creates tables, seeds data."""
import sys
sys.path.insert(0, ".")

from app.core.config import get_settings
from app.core.database import engine, Base, SessionLocal
from app.models.user import User, UserRole
from app.models.slot import Assembly, AssemblySlot
from app.models.content import ContentSubmission
from app.models.badge import Badge, UserBadge
from app.models.content_library import ContentLibraryItem, LibraryCategory
from app.core.security import hash_password

settings = get_settings()
print(f"Database: {settings.DATABASE_URL.split('@')[-1] if '@' in settings.DATABASE_URL else settings.DATABASE_URL}")
print(f"Driver: {'PostgreSQL' if 'postgresql' in settings.DATABASE_URL else 'SQLite'}")

try:
    with engine.connect() as conn:
        print("Connection: OK")
except Exception as e:
    print(f"Connection FAILED: {e}")
    sys.exit(1)

Base.metadata.create_all(bind=engine)
print("Tables created: OK")

db = SessionLocal()

try:
    admin = db.query(User).filter(User.username == "admin").first()
    if not admin:
        db.add(User(
            username="admin",
            email="admin@school.edu",
            hashed_password=hash_password("admin123"),
            full_name="Administrator",
            role=UserRole.ADMIN,
        ))
        db.commit()
        print("Admin user created: admin / admin123")
    else:
        print("Admin user exists: skipping")
except Exception as e:
    print(f"Admin check: {e}")
    db.rollback()

print("Setup complete.")
db.close()
