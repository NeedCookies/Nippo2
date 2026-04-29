import logging
from typing import Optional

from openai import AsyncOpenAI
from src.config import settings

logger = logging.getLogger(__name__)


class ApiLlmService:
    def __init__(self):
        self.client = AsyncOpenAI(
            base_url=settings.api_base_url,
            api_key=settings.api_key,
            timeout=120.0
        )
        self.model = settings.model_name

    async def is_connected(self) -> bool:
        try:
            await self.client.chat.completions.create(
                model=self.model,
                messages=[{"role": "user", "content": "hi"}],
                max_tokens=5
            )
            return True
        except Exception as e:
            logger.error(f"API LLM connection failed: {e}")
            return False

    async def generate(
        self,
        prompt: str,
        system: Optional[str] = None,
        temperature: float = 0.7,
        max_tokens: int = 2048
    ) -> str:
        messages = []
        if system:
            messages.append({"role": "system", "content": system})
        messages.append({"role": "user", "content": prompt})

        logger.info(f"Calling API LLM with model: {self.model}")

        response = await self.client.chat.completions.create(
            model=self.model,
            messages=messages,
            temperature=temperature,
            max_tokens=max_tokens
        )
        return response.choices[0].message.content or ""

    async def generate_json(
        self,
        prompt: str,
        system: Optional[str] = None
    ) -> dict:
        json_system = (system or "") + "\n\nОтвет ДОЛЖЕН быть только валидным JSON без markdown блоков."

        response_text = await self.generate(
            prompt=prompt,
            system=json_system,
            temperature=0.3,
            max_tokens=2048
        )

        import json
        import re
        response_text = response_text.strip()

        if response_text.startswith("```"):
            lines = response_text.split("\n")
            response_text = "\n".join(lines[1:-1] if lines[-1] == "```" else lines[1:])

        response_text = re.sub(r'"\s+(\w+)"', r'"\1"', response_text)

        try:
            return json.loads(response_text)
        except json.JSONDecodeError as e:
            logger.error(f"Failed to parse JSON: {e}\nResponse: {response_text[:500]}")

            json_match = re.search(r'\{[\s\S]*\}', response_text)
            if json_match:
                try:
                    return json.loads(json_match.group())
                except json.JSONDecodeError:
                    pass

            raise ValueError(f"Invalid JSON response: {response_text[:200]}")

    async def close(self):
        await self.client.close()


api_llm_service = ApiLlmService()
