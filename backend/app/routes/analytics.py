from fastapi import APIRouter, Depends
from sqlalchemy.orm import Session
from sqlalchemy import func
from ..core.database import get_db
from ..models.user import User, UserRole
from ..models.content import ContentSubmission, SubmissionStatus
from ..models.slot import Assembly, AssemblySlot
from ..dependencies import get_current_user

router = APIRouter(prefix="/analytics", tags=["analytics"])


@router.get("/overview")
def get_overview(db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    total_users = db.query(User).count()
    total_submissions = db.query(ContentSubmission).count()
    approved = db.query(ContentSubmission).filter(ContentSubmission.status == SubmissionStatus.APPROVED).count()
    total_assemblies = db.query(Assembly).count()
    total_slots = db.query(AssemblySlot).count()
    return {
        "total_users": total_users,
        "total_submissions": total_submissions,
        "approved_submissions": approved,
        "total_assemblies": total_assemblies,
        "total_slots": total_slots,
    }


@router.get("/top-contributors")
def top_contributors(db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    users = db.query(User).order_by(User.points.desc()).limit(10).all()
    return [{"id": u.id, "full_name": u.full_name, "points": u.points, "role": u.role.value} for u in users]


@router.get("/content-trends")
def content_trends(db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    from ..models.slot import SlotType
    rows = (
        db.query(ContentSubmission.slot_type, func.count(ContentSubmission.id))
        .group_by(ContentSubmission.slot_type)
        .all()
    )
    return {row[0]: row[1] for row in rows}
