import httpx
import logging
from typing import Optional

from src.config import settings

logger = logging.getLogger(__name__)


class OllamaService:
    def __init__(self):
        self.base_url = settings.ollama_host
        self.model = settings.model_name
        self._client: Optional[httpx.AsyncClient] = None

    @property
    def client(self) -> httpx.AsyncClient:
        if self._client is None:
            self._client = httpx.AsyncClient(
                base_url=self.base_url,
                timeout=120.0
            )
        return self._client

    async def close(self):
        if self._client:
            await self._client.aclose()
            self._client = None

    async def is_connected(self) -> bool:
        try:
            response = await self.client.get("/api/tags")
            return response.status_code == 200
        except Exception as e:
            logger.error(f"Ollama connection failed: {e}")
            return False

    async def generate(
        self,
        prompt: str,
        system: Optional[str] = None,
        think: bool = False,
        temperature: float = 0.7,
        num_predict: int = 2048
    ) -> str:
        """Generate response from Ollama."""
        payload = {
            "model": self.model,
            "prompt": prompt,
            "stream": False,
            "options": {
                "temperature": temperature,
                "num_predict": num_predict
            }
        }

        if system:
            payload["system"] = system

        if not think and "qwen" in self.model.lower():
            payload["think"] = False

        logger.info(f"Calling Ollama with model: {self.model}")

        response = await self.client.post("/api/generate", json=payload)
        response.raise_for_status()

        result = response.json()
        return result.get("response", "")

    async def generate_json(
        self,
        prompt: str,
        system: Optional[str] = None
    ) -> dict:
        """Generate JSON response from Ollama."""
        json_system = (system or "") + "\n\nОтвет ДОЛЖЕН быть только валидным JSON без markdown блоков."

        response_text = await self.generate(
            prompt=prompt,
            system=json_system,
            think=False,
            temperature=0.3,
            num_predict=2048
        )

        import json, re
        response_text = response_text.strip()

        # Убираем markdown блоки
        if response_text.startswith("```"):
            lines = response_text.split("\n")
            response_text = "\n".join(lines[1:-1] if lines[-1] == "```" else lines[1:])

        # Фиксим частую ошибку LLM: лишние пробелы в ключах JSON (" "key" → "key")
        response_text = re.sub(r'"\s+(\w+)"', r'"\1"', response_text)

        # Пытаемся распарсить
        try:
            return json.loads(response_text)
        except json.JSONDecodeError as e:
            logger.error(f"Failed to parse JSON: {e}\nResponse: {response_text[:500]}")

            # Пробуем найти JSON блок внутри текста
            json_match = re.search(r'\{[\s\S]*\}', response_text)
            if json_match:
                try:
                    return json.loads(json_match.group())
                except json.JSONDecodeError:
                    pass

            raise ValueError(f"Invalid JSON response: {response_text[:200]}")


ollama_service = OllamaService()
