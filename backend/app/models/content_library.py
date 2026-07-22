import enum
from datetime import datetime, timezone
from sqlalchemy import String, Enum, Integer, DateTime, Text
from sqlalchemy.orm import Mapped, mapped_column
from ..core.database import Base


class LibraryCategory(str, enum.Enum):
    IDIOM = "idiom"
    QUOTE = "quote"
    WORD = "word"
    THOUGHT = "thought"


class ContentLibraryItem(Base):
    __tablename__ = "content_library"

    id: Mapped[int] = mapped_column(primary_key=True)
    category: Mapped[LibraryCategory] = mapped_column(Enum(LibraryCategory))
    title: Mapped[str] = mapped_column(String(200))
    body: Mapped[str] = mapped_column(Text)
    source: Mapped[str | None] = mapped_column(String(200))
    times_used: Mapped[int] = mapped_column(Integer, default=0)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=lambda: datetime.now(timezone.utc))
