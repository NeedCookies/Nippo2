from pydantic_settings import BaseSettings


class Settings(BaseSettings):
    ollama_host: str = "http://localhost:11434"
    chromadb_host: str = "localhost"
    chromadb_port: int = 8000
    model_name: str = "qwen3:8b"
    embedding_model: str = "mxbai-embed-large"
    log_level: str = "INFO"

    class Config:
        env_file = ".env"
        env_file_encoding = "utf-8"


settings = Settings()
