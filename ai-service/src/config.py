from pydantic_settings import BaseSettings
from typing import Literal
from dotenv import load_dotenv

load_dotenv()


class Settings(BaseSettings):
    ollama_host: str = "http://localhost:11434"
    chromadb_host: str = "localhost"
    chromadb_port: int = 8000
    model_name: str = "qwen3:8b"
    embedding_model: str = "mxbai-embed-large"
    log_level: str = "INFO"
    
    llm_provider: Literal["ollama", "api"] = "ollama"
    api_base_url: str = "https://api.groq.com/openai/v1"
    api_key: str = ""

    model_config = {"case_sensitive": False, "protected_namespaces": ()}


settings = Settings()
