import os
from pathlib import Path

from dotenv import load_dotenv

load_dotenv()

CLS_API_KEY = os.getenv("CLS_API_KEY", "demo-secret-key")
CLS_BASE_PATH = os.getenv("CLS_BASE_PATH", "/hugin/v1").rstrip("/") or "/hugin/v1"
SETTINGS_HASH_VALUE = os.getenv("CLS_SETTINGS_HASH", "1234567890abcdef")

_DEFAULT_DATA_DIR = Path(__file__).resolve().parents[3] / "data"
CLS_DATA_DIR = Path(os.getenv("CLS_DATA_DIR", str(_DEFAULT_DATA_DIR)))
