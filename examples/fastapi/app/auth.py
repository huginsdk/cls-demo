from fastapi import Header, HTTPException, Request

from app.config import CLS_API_KEY


def utc_now_iso() -> str:
    from datetime import datetime, timezone

    return datetime.now(timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")


def require_api_key(
    request: Request,
    x_api_key: str | None = Header(default=None, alias="X-ApiKey"),
) -> None:
    if not x_api_key or x_api_key != CLS_API_KEY:
        instance = request.url.path
        raise HTTPException(
            status_code=401,
            detail={
                "status": "ERROR",
                "error": {
                    "code": "PASSWORD_NOT_ACCEPTED",
                    "title": "Şifre hatalı",
                    "description": "Şifre hatalı",
                },
                "metadata": {"instance": instance, "timestamp": utc_now_iso()},
            },
        )
