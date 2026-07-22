from pydantic import BaseModel
from datetime import datetime
from .models.user import UserRole, TeacherType


class UserCreate(BaseModel):
    username: str
    email: str
    password: str
    full_name: str
    role: UserRole = UserRole.STUDENT
    teacher_type: TeacherType | None = None
    grade: str | None = None


class UserLogin(BaseModel):
    username: str
    password: str


class UserResponse(BaseModel):
    id: int
    username: str
    email: str
    full_name: str
    role: UserRole
    teacher_type: TeacherType | None
    grade: str | None
    points: int
    created_at: datetime

    model_config = {"from_attributes": True}


class Token(BaseModel):
    access_token: str
    token_type: str = "bearer"
    user: UserResponse
