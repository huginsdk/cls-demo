from typing import Any

from fastapi import APIRouter, Depends, Header
from fastapi.responses import JSONResponse
from pydantic import BaseModel

from app.auth import require_api_key, utc_now_iso
from app.config import SETTINGS_HASH_VALUE
from app.store import get_order_detail, list_open_orders, save_order_result

router = APIRouter(prefix="/orders", tags=["Siparişler"])


class OrderResultBody(BaseModel):
    code: str
    title: str
    description: str


def _metadata(instance: str | None = None, **extra: Any) -> dict[str, Any]:
    meta: dict[str, Any] = {"timestamp": utc_now_iso()}
    if instance:
        meta["instance"] = instance
    meta.update(extra)
    return meta


@router.get("")
def list_orders(
    _: None = Depends(require_api_key),
    x_settings_hash: str | None = Header(default=None, alias="X-Settings-Hash"),
):
    orders = list_open_orders()
    settings_hash = x_settings_hash or SETTINGS_HASH_VALUE

    if not orders:
        return JSONResponse(
            status_code=204,
            content={
                "status": "SUCCESS",
                "error": {
                    "code": "ERR_NO_ORDER",
                    "title": "Sipariş yok",
                    "description": "Sistemde cihaza uygun sipariş bulunmuyor.",
                },
                "metadata": _metadata(instance="/orders"),
            },
        )

    return {
        "status": "SUCCESS",
        "data": {"orders": orders},
        "metadata": _metadata(settingsHashValue=settings_hash),
    }


@router.get("/{order_id}")
def get_order(
    order_id: str,
    _: None = Depends(require_api_key),
):
    detail = get_order_detail(order_id)
    if detail is None:
        return JSONResponse(
            status_code=404,
            content={
                "status": "NOT FOUND",
                "error": {
                    "code": "ERR_NO_ORDER",
                    "title": "Sipariş yok",
                    "description": "Sipariş numarasına ait sipariş bulunamadı.",
                },
                "metadata": _metadata(instance=f"/orders/{order_id}"),
            },
        )

    return {
        "status": "SUCCESS",
        "data": detail,
        "metadata": _metadata(),
    }


@router.post("/{order_id}/result")
def order_result(
    order_id: str,
    body: OrderResultBody,
    _: None = Depends(require_api_key),
):
    save_order_result(order_id, body.model_dump())

    return {
        "status": "SUCCESS",
        "metadata": _metadata(instance=f"/orders/{order_id}/result"),
    }
