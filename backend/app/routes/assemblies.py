import random
from fastapi import APIRouter, Depends, HTTPException
from sqlalchemy.orm import Session
from ..core.database import get_db
from ..models.slot import Assembly, AssemblySlot, SlotStatus, SlotType
from ..models.user import User, UserRole
from ..models.content_library import ContentLibraryItem, LibraryCategory
from ..schemas_assembly import AssemblyCreate, AssemblyUpdate, AssemblyResponse, SlotCreate, SlotUpdate, SlotResponse, AssemblyWithSlots, SlotReorder
from ..dependencies import get_current_user, require_role

router = APIRouter(prefix="/assemblies", tags=["assemblies"])


@router.post("/", response_model=AssemblyResponse)
def create_assembly(data: AssemblyCreate, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    assembly = Assembly(
        title=data.title,
        assembly_date=data.assembly_date,
        start_time=data.start_time,
        end_time=data.end_time,
        description=data.description,
    )
    db.add(assembly)
    db.commit()
    db.refresh(assembly)
    return AssemblyResponse.model_validate(assembly)


@router.get("/", response_model=list[AssemblyResponse])
def list_assemblies(db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    assemblies = db.query(Assembly).order_by(Assembly.assembly_date.desc()).all()
    return [AssemblyResponse.model_validate(a) for a in assemblies]


@router.get("/{assembly_id}", response_model=AssemblyWithSlots)
def get_assembly(assembly_id: int, db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    assembly = db.query(Assembly).filter(Assembly.id == assembly_id).first()
    if not assembly:
        raise HTTPException(status_code=404, detail="Assembly not found")
    slots = db.query(AssemblySlot).filter(AssemblySlot.assembly_id == assembly_id).order_by(AssemblySlot.order).all()
    return AssemblyWithSlots(
        assembly=AssemblyResponse.model_validate(assembly),
        slots=[SlotResponse.model_validate(s) for s in slots],
    )


@router.delete("/{assembly_id}")
def delete_assembly(assembly_id: int, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    assembly = db.query(Assembly).filter(Assembly.id == assembly_id).first()
    if not assembly:
        raise HTTPException(status_code=404, detail="Assembly not found")
    db.query(AssemblySlot).filter(AssemblySlot.assembly_id == assembly_id).delete()
    db.delete(assembly)
    db.commit()
    return {"message": "Deleted"}


@router.put("/{assembly_id}", response_model=AssemblyResponse)
def update_assembly(assembly_id: int, data: AssemblyUpdate, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    assembly = db.query(Assembly).filter(Assembly.id == assembly_id).first()
    if not assembly:
        raise HTTPException(status_code=404, detail="Assembly not found")
    for field, value in data.model_dump(exclude_unset=True).items():
        setattr(assembly, field, value)
    db.commit()
    db.refresh(assembly)
    return AssemblyResponse.model_validate(assembly)


@router.put("/slots/{slot_id}", response_model=SlotResponse)
def update_slot(slot_id: int, data: SlotUpdate, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    slot = db.query(AssemblySlot).filter(AssemblySlot.id == slot_id).first()
    if not slot:
        raise HTTPException(status_code=404, detail="Slot not found")
    for field, value in data.model_dump(exclude_unset=True).items():
        setattr(slot, field, value)
    db.commit()
    db.refresh(slot)
    return SlotResponse.model_validate(slot)


@router.post("/{assembly_id}/slots", response_model=SlotResponse)
def add_slot(assembly_id: int, data: SlotCreate, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    assembly = db.query(Assembly).filter(Assembly.id == assembly_id).first()
    if not assembly:
        raise HTTPException(status_code=404, detail="Assembly not found")
    slot = AssemblySlot(assembly_id=assembly_id, **data.model_dump())
    db.add(slot)
    db.commit()
    db.refresh(slot)
    return SlotResponse.model_validate(slot)


@router.put("/{assembly_id}/slots/reorder")
def reorder_slots(assembly_id: int, data: SlotReorder, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    for idx, slot_id in enumerate(data.slot_ids):
        slot = db.query(AssemblySlot).filter(AssemblySlot.id == slot_id, AssemblySlot.assembly_id == assembly_id).first()
        if slot:
            slot.order = idx + 1
    db.commit()
    return {"message": "Reordered"}


@router.delete("/slots/{slot_id}")
def delete_slot(slot_id: int, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    slot = db.query(AssemblySlot).filter(AssemblySlot.id == slot_id).first()
    if not slot:
        raise HTTPException(status_code=404, detail="Slot not found")
    db.delete(slot)
    db.commit()
    return {"message": "Deleted"}


@router.post("/slots/{slot_id}/claim", response_model=SlotResponse)
def claim_slot(slot_id: int, db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    slot = db.query(AssemblySlot).filter(AssemblySlot.id == slot_id).first()
    if not slot:
        raise HTTPException(status_code=404, detail="Slot not found")
    if slot.status != SlotStatus.OPEN:
        raise HTTPException(status_code=400, detail="Slot is not available")
    slot.claimed_by = user.id
    slot.status = SlotStatus.CLAIMED
    db.commit()
    db.refresh(slot)
    return SlotResponse.model_validate(slot)


@router.post("/slots/{slot_id}/unclaim", response_model=SlotResponse)
def unclaim_slot(slot_id: int, db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    slot = db.query(AssemblySlot).filter(AssemblySlot.id == slot_id).first()
    if not slot:
        raise HTTPException(status_code=404, detail="Slot not found")
    if slot.claimed_by != user.id and user.role not in (UserRole.TEACHER, UserRole.ADMIN):
        raise HTTPException(status_code=403, detail="Not your slot")
    slot.claimed_by = None
    slot.status = SlotStatus.OPEN
    db.commit()
    db.refresh(slot)
    return SlotResponse.model_validate(slot)


@router.post("/slots/{slot_id}/auto-fill", response_model=SlotResponse)
def auto_fill_slot(slot_id: int, db: Session = Depends(get_db), user: User = Depends(require_role(UserRole.TEACHER, UserRole.ADMIN))):
    slot = db.query(AssemblySlot).filter(AssemblySlot.id == slot_id).first()
    if not slot:
        raise HTTPException(status_code=404, detail="Slot not found")

    category_map = {
        SlotType.IDIOM: LibraryCategory.IDIOM,
        SlotType.THOUGHT: LibraryCategory.QUOTE,
        SlotType.WORD_OF_DAY: LibraryCategory.WORD,
    }
    category = category_map.get(slot.slot_type)
    if category:
        items = db.query(ContentLibraryItem).filter(ContentLibraryItem.category == category).all()
        if items:
            item = random.choice(items)
            slot.auto_fill_content = f"{item.title} — {item.body}"
            item.times_used += 1

    if not slot.auto_fill_content:
        defaults = {
            SlotType.WORD_OF_DAY: "Ephemeral — Lasting for a very short time.",
            SlotType.IDIOM: "Break the ice — To initiate conversation in an awkward situation.",
            SlotType.THOUGHT: "The only way to do great work is to love what you do. — Steve Jobs",
            SlotType.ANNOUNCEMENT: "No announcements today.",
            SlotType.PRAYER: "Let us be grateful for this new day.",
            SlotType.PLEDGE: "I pledge to do my best today.",
            SlotType.ADVERTISEMENT: "Join our school clubs! Visit the main office for more information.",
        }
        slot.auto_fill_content = defaults.get(slot.slot_type, "Content pending")

    slot.status = SlotStatus.AUTO_FILLED
    db.commit()
    db.refresh(slot)
    return SlotResponse.model_validate(slot)


@router.get("/slots/open", response_model=list[SlotResponse])
def list_open_slots(db: Session = Depends(get_db), user: User = Depends(get_current_user)):
    slots = db.query(AssemblySlot).filter(AssemblySlot.status == SlotStatus.OPEN).all()
    return [SlotResponse.model_validate(s) for s in slots]
