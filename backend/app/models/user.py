import enum
from datetime import datetime, timezone
from sqlalchemy import String, Enum, Integer, DateTime, ForeignKey, Boolean, Text
from sqlalchemy.orm import Mapped, mapped_column, relationship
from ..core.database import Base


class UserRole(str, enum.Enum):
    STUDENT = "student"
    TEACHER = "teacher"
    ADMIN = "admin"


class TeacherType(str, enum.Enum):
    PGT = "PGT"
    TGT = "TGT"


class User(Base):
    __tablename__ = "users"

    id: Mapped[int] = mapped_column(primary_key=True)
    username: Mapped[str] = mapped_column(String(50), unique=True, index=True)
    email: Mapped[str] = mapped_column(String(120), unique=True, index=True)
    hashed_password: Mapped[str] = mapped_column(String(200))
    full_name: Mapped[str] = mapped_column(String(100))
    role: Mapped[UserRole] = mapped_column(Enum(UserRole), default=UserRole.STUDENT)
    teacher_type: Mapped[TeacherType | None] = mapped_column(Enum(TeacherType), nullable=True)
    grade: Mapped[str | None] = mapped_column(String(20))
    points: Mapped[int] = mapped_column(Integer, default=0)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=lambda: datetime.now(timezone.utc))

    submissions = relationship("ContentSubmission", back_populates="author", foreign_keys="[ContentSubmission.author_id]")
    badges = relationship("UserBadge", back_populates="user")
    claimed_slots = relationship("AssemblySlot", back_populates="claimed_by_user")
