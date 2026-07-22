import enum
from datetime import datetime, date, timezone
from sqlalchemy import String, Enum, Integer, DateTime, Date, ForeignKey, Text, Boolean
from sqlalchemy.orm import Mapped, mapped_column, relationship
from ..core.database import Base


class SlotType(str, enum.Enum):
    WORD_OF_DAY = "word_of_day"
    IDIOM = "idiom"
    THOUGHT = "thought"
    ANNOUNCEMENT = "announcement"
    PRAYER = "prayer"
    PLEDGE = "pledge"
    ADVERTISEMENT = "advertisement"
    CUSTOM = "custom"


class SlotStatus(str, enum.Enum):
    OPEN = "open"
    CLAIMED = "claimed"
    SUBMITTED = "submitted"
    APPROVED = "approved"
    REJECTED = "rejected"
    AUTO_FILLED = "auto_filled"


class Assembly(Base):
    __tablename__ = "assemblies"

    id: Mapped[int] = mapped_column(primary_key=True)
    title: Mapped[str] = mapped_column(String(200))
    assembly_date: Mapped[date] = mapped_column(Date, index=True)
    start_time: Mapped[str] = mapped_column(String(10))
    end_time: Mapped[str | None] = mapped_column(String(10))
    description: Mapped[str | None] = mapped_column(Text)
    is_active: Mapped[bool] = mapped_column(Boolean, default=True)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=lambda: datetime.now(timezone.utc))

    slots = relationship("AssemblySlot", back_populates="assembly", order_by="AssemblySlot.order")


class AssemblySlot(Base):
    __tablename__ = "assembly_slots"

    id: Mapped[int] = mapped_column(primary_key=True)
    assembly_id: Mapped[int] = mapped_column(ForeignKey("assemblies.id"))
    slot_type: Mapped[SlotType] = mapped_column(Enum(SlotType))
    title: Mapped[str] = mapped_column(String(100))
    description: Mapped[str | None] = mapped_column(Text)
    order: Mapped[int] = mapped_column(Integer)
    duration_minutes: Mapped[int] = mapped_column(Integer, default=3)
    start_time: Mapped[str | None] = mapped_column(String(10))
    end_time: Mapped[str | None] = mapped_column(String(10))
    status: Mapped[SlotStatus] = mapped_column(Enum(SlotStatus), default=SlotStatus.OPEN)
    claimed_by: Mapped[int | None] = mapped_column(ForeignKey("users.id"))
    content_id: Mapped[int | None] = mapped_column(ForeignKey("content_submissions.id"))
    auto_fill_content: Mapped[str | None] = mapped_column(Text)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=lambda: datetime.now(timezone.utc))

    assembly = relationship("Assembly", back_populates="slots")
    claimed_by_user = relationship("User", back_populates="claimed_slots")
