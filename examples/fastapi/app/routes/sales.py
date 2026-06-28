import uuid
from typing import Any

from fastapi import APIRouter, Depends, Request

from app.auth import require_api_key, utc_now_iso
from app.store import save_sale

router = APIRouter(prefix="/sales", tags=["Satışlar"])


@router.post("")
async def save_sale_endpoint(
    request: Request,
    _: None = Depends(require_api_key),
):
    body: dict[str, Any] = await request.json()
    save_sale(body)
    confirmation = f"{uuid.uuid4()}-{uuid.uuid4().hex[:12]}"

    return {
        "status": "SUCCESS",
        "data": {"confirmationCode": confirmation},
        "metadata": {"timestamp": utc_now_iso()},
    }
