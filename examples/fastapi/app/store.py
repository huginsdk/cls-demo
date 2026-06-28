"""Dosya tabanlı sipariş ve satış verisi — data/orders ve data/sales."""

from __future__ import annotations

import json
import os
import re
from copy import deepcopy
from pathlib import Path
from typing import Any

from app.config import CLS_DATA_DIR

ORDERS_DIR = CLS_DATA_DIR / "orders"
SALES_DIR = CLS_DATA_DIR / "sales"

_demo_mode = os.getenv("CLS_DEMO_MODE", "default")


def _read_json(path: Path) -> Any:
    with path.open(encoding="utf-8") as f:
        return json.load(f)


def _write_json(path: Path, data: Any) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)
        f.write("\n")


def _safe_filename(name: str) -> str:
    safe = re.sub(r"[^\w\-.]", "_", name.strip())
    return safe or "unknown"


def list_open_orders() -> list[dict[str, str]]:
    if _demo_mode == "empty":
        return []

    index_path = ORDERS_DIR / "index.json"
    if not index_path.exists():
        return []

    orders: list[dict[str, str]] = _read_json(index_path)
    if _demo_mode == "single":
        return [deepcopy(orders[0])] if orders else []
    return deepcopy(orders)


def get_order_detail(order_id: str) -> dict[str, Any] | None:
    path = ORDERS_DIR / f"order-{order_id}.json"
    if not path.exists():
        return None
    return deepcopy(_read_json(path))


def save_order_result(order_id: str, body: dict[str, Any]) -> Path:
    path = ORDERS_DIR / f"result-{order_id}.json"
    _write_json(path, body)
    return path


def save_sale(body: dict[str, Any]) -> Path:
    title = body.get("documentTitle") or body.get("saleType") or "sale"
    path = SALES_DIR / f"{_safe_filename(str(title))}.json"
    _write_json(path, body)
    return path
