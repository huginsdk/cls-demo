from fastapi import FastAPI
from fastapi.exceptions import HTTPException
from fastapi.responses import JSONResponse

from app.config import CLS_BASE_PATH
from app.routes import orders, sales

app = FastAPI(
    title="Hugin Cloud Link",
    description="Cloud Link REST MVP sunucusu (demo)",
    version="1.0.0",
)


@app.exception_handler(HTTPException)
async def http_exception_handler(_request, exc: HTTPException):
    if isinstance(exc.detail, dict):
        return JSONResponse(status_code=exc.status_code, content=exc.detail)
    return JSONResponse(status_code=exc.status_code, content={"detail": exc.detail})


@app.get("/health")
def health():
    return {"status": "ok"}


api = FastAPI()
api.include_router(orders.router)
api.include_router(sales.router)

# Temel yol altında API'yi bağla
app.mount(CLS_BASE_PATH, api)
