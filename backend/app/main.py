from pathlib import Path
from fastapi import FastAPI, Request
from fastapi.middleware.cors import CORSMiddleware
from fastapi.staticfiles import StaticFiles
from fastapi.responses import FileResponse
from .core.config import get_settings
from .core.database import engine, Base
from .routes import auth, assemblies, content, analytics, library, ai_suggestions, dictionary
from .models import user, slot, content as content_model, badge, content_library

settings = get_settings()

app = FastAPI(title="MindSpark Portal", version="1.0.0")

app.add_middleware(
    CORSMiddleware,
    allow_origins=settings.ALLOWED_ORIGINS.split(","),
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

app.include_router(auth.router)
app.include_router(assemblies.router)
app.include_router(content.router)
app.include_router(analytics.router)
app.include_router(library.router)
app.include_router(ai_suggestions.router)
app.include_router(dictionary.router)

DIST_DIR = Path(__file__).resolve().parent.parent.parent / "frontend" / "dist"


@app.on_event("startup")
def on_startup():
    Base.metadata.create_all(bind=engine)


@app.get("/api")
def api_root():
    return {"message": "MindSpark Portal API", "version": "1.0.0"}


if DIST_DIR.exists():
    app.mount("/assets", StaticFiles(directory=DIST_DIR / "assets"), name="assets")

    @app.get("/{full_path:path}")
    async def serve_spa(full_path: str):
        file_path = DIST_DIR / full_path
        if file_path.is_file():
            return FileResponse(file_path)
        return FileResponse(DIST_DIR / "index.html")
