from pydantic import BaseModel
from datetime import date
from .models.slot import SlotType, SlotStatus


class AssemblyCreate(BaseModel):
    title: str
    assembly_date: date
    start_time: str
    end_time: str | None = None
    description: str | None = None


class AssemblyUpdate(BaseModel):
    title: str | None = None
    assembly_date: date | None = None
    start_time: str | None = None
    end_time: str | None = None
    description: str | None = None
    is_active: bool | None = None


class AssemblyResponse(BaseModel):
    id: int
    title: str
    assembly_date: date
    start_time: str
    end_time: str | None
    description: str | None
    is_active: bool

    model_config = {"from_attributes": True}


class SlotCreate(BaseModel):
    slot_type: SlotType
    title: str
    description: str | None = None
    order: int
    duration_minutes: int = 3
    start_time: str | None = None
    end_time: str | None = None
    auto_fill_content: str | None = None


class SlotUpdate(BaseModel):
    slot_type: SlotType | None = None
    title: str | None = None
    description: str | None = None
    order: int | None = None
    duration_minutes: int | None = None
    start_time: str | None = None
    end_time: str | None = None
    auto_fill_content: str | None = None


class SlotResponse(BaseModel):
    id: int
    assembly_id: int
    slot_type: SlotType
    title: str
    description: str | None
    order: int
    duration_minutes: int
    start_time: str | None
    end_time: str | None
    status: SlotStatus
    claimed_by: int | None
    content_id: int | None
    auto_fill_content: str | None

    model_config = {"from_attributes": True}


class SlotReorder(BaseModel):
    slot_ids: list[int]


class AssemblyWithSlots(BaseModel):
    assembly: AssemblyResponse
    slots: list[SlotResponse]
