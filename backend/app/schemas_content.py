from pydantic import BaseModel
from datetime import datetime
from .models.content import SubmissionStatus


class ContentSubmit(BaseModel):
    slot_type: str
    title: str
    body: str
    source: str | None = None
    slot_id: int | None = None


class ContentResponse(BaseModel):
    id: int
    author_id: int
    slot_type: str
    title: str
    body: str
    source: str | None
    status: SubmissionStatus
    reviewed_by: int | None
    review_note: str | None
    points_awarded: int
    slot_id: int | None = None
    created_at: datetime

    model_config = {"from_attributes": True}


class ContentReview(BaseModel):
    status: SubmissionStatus
    review_note: str | None = None
