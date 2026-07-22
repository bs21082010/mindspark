from datetime import datetime, timezone
from fastapi import APIRouter, Depends, HTTPException
from sqlalchemy.orm import Session
from ..core.database import get_db
from ..models.content import ContentSubmission, SubmissionStatus
from ..models.slot import AssemblySlot, SlotStatus
from ..models.user import User, UserRole
from ..schemas_content import ContentSubmit, ContentResponse, ContentReview
from ..dependencies import get_current_user, require_role

router = APIRouter(prefix="/content", tags=["content"])


@router.post("/", response_model=ContentResponse)
def submit_content(data: ContentSubmit, db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    submission = ContentSubmission(
        author_id=user.id,
        slot_type=data.slot_type,
        title=data.title,
        body=data.body,
        source=data.source,
        slot_id=data.slot_id,
    )
    db.add(submission)
    db.flush()

    if data.slot_id:
        slot = db.query(AssemblySlot).filter(AssemblySlot.id == data.slot_id).first()
        if slot:
            slot.content_id = submission.id
            slot.status = SlotStatus.SUBMITTED

    db.commit()
    db.refresh(submission)
    return ContentResponse.model_validate(submission)


@router.get("/", response_model=list[ContentResponse])
def list_submissions(db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    if user.role in (UserRole.TEACHER, UserRole.ADMIN):
        subs = db.query(ContentSubmission).order_by(ContentSubmission.created_at.desc()).all()
    else:
        subs = db.query(ContentSubmission).filter(ContentSubmission.author_id == user.id).order_by(ContentSubmission.created_at.desc()).all()
    return [ContentResponse.model_validate(s) for s in subs]


@router.get("/pending", response_model=list[ContentResponse])
def pending_reviews(db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    subs = db.query(ContentSubmission).filter(ContentSubmission.status == SubmissionStatus.PENDING).all()
    return [ContentResponse.model_validate(s) for s in subs]


@router.get("/{submission_id}", response_model=ContentResponse)
def get_submission(submission_id: int, db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    sub = db.query(ContentSubmission).filter(ContentSubmission.id == submission_id).first()
    if not sub:
        raise HTTPException(status_code=404, detail="Submission not found")
    return ContentResponse.model_validate(sub)


@router.put("/{submission_id}/review", response_model=ContentResponse)
def review_content(submission_id: int, data: ContentReview, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    sub = db.query(ContentSubmission).filter(ContentSubmission.id == submission_id).first()
    if not sub:
        raise HTTPException(status_code=404, detail="Submission not found")
    sub.status = data.status
    sub.reviewed_by = user.id
    sub.review_note = data.review_note
    sub.reviewed_at = datetime.now(timezone.utc)
    if data.status == SubmissionStatus.APPROVED:
        sub.points_awarded = 10
        user_obj = db.query(User).filter(User.id == sub.author_id).first()
        if user_obj:
            user_obj.points += 10
        if sub.slot_id:
            slot = db.query(AssemblySlot).filter(AssemblySlot.id == sub.slot_id).first()
            if slot:
                slot.status = SlotStatus.APPROVED
    elif data.status == SubmissionStatus.REJECTED:
        if sub.slot_id:
            slot = db.query(AssemblySlot).filter(AssemblySlot.id == sub.slot_id).first()
            if slot:
                slot.status = SlotStatus.CLAIMED
                slot.content_id = None
    db.commit()
    db.refresh(sub)
    return ContentResponse.model_validate(sub)
