# MindSpark

![CI](https://github.com/bs21082010/mindspark/actions/workflows/ci.yml/badge.svg)
![License: MIT](https://img.shields.io/badge/License-MIT-22c55e.svg)

Multi-platform **MindSpark** workspace containing the web frontend (`frontend/`), backend API (`backend/`), Docker Compose stack (`docker-compose.yml`), and .NET/MAUI/Wasm modules (`MindSpark*`).

## Quick Start (Docker Compose)
```bash
cp .env.example .env
docker compose up --build
```

- Frontend: `http://localhost`
- Backend API: `http://localhost:8000`
- PostgreSQL: `localhost:5432`

## License
MIT — see [LICENSE](LICENSE).
