import random
from fastapi import APIRouter, Depends
from sqlalchemy.orm import Session
from ..core.database import get_db
from ..models.content_library import ContentLibraryItem, LibraryCategory
from ..models.user import User
from ..dependencies import get_current_user

router = APIRouter(prefix="/library", tags=["content-library"])


@router.get("/")
def list_library(category: LibraryCategory | None = None, db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    q = db.query(ContentLibraryItem)
    if category:
        q = q.filter(ContentLibraryItem.category == category)
    items = q.all()
    return [
        {"id": i.id, "category": i.category.value, "title": i.title, "body": i.body, "source": i.source, "times_used": i.times_used}
        for i in items
    ]


@router.post("/")
def add_library_item(category: LibraryCategory, title: str, body: str, source: str | None = None, db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    item = ContentLibraryItem(category=category, title=title, body=body, source=source)
    db.add(item)
    db.commit()
    db.refresh(item)
    return {"id": item.id, "message": "Added to library"}


@router.get("/random")
def get_random(category: LibraryCategory, db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    items = db.query(ContentLibraryItem).filter(ContentLibraryItem.category == category).all()
    if not items:
        return {"message": "No items available"}
    item = random.choice(items)
    item.times_used += 1
    db.commit()
    return {"id": item.id, "title": item.title, "body": item.body, "source": item.source}
