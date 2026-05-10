import logging
from src.config import settings
from src.services.ollama_service import ollama_service
from src.services.api_llm_service import api_llm_service
from src.prompts.answer_check_prompts import (
    SYSTEM_PROMPT_ANSWER_CHECK,
    build_answer_check_prompt
)

logger = logging.getLogger(__name__)


def get_llm_service():
    if settings.llm_provider == "api":
        return api_llm_service
    return ollama_service


class AnswerCheckService:
    async def check_answer(
        self,
        question_text: str,
        student_answer: str,
        lessons_content: list
    ) -> dict:
        """Проверить ответ студента по критериям."""
        logger.info("Checking answer for question")

        lessons_context = ""
        if lessons_content:
            lessons_context = "\n\nКОНТЕКСТ ИЗ УРОКОВ:\n"
            for lesson in lessons_content:
                lessons_context += f"\n--- {lesson['title']} ---\n{lesson['content']}\n"

        prompt = build_answer_check_prompt(
            question_text=question_text,
            student_answer=student_answer,
            lessons_context=lessons_context
        )

        try:
            llm = get_llm_service()
            result = await llm.generate_json(
                prompt=prompt,
                system=SYSTEM_PROMPT_ANSWER_CHECK
            )

            # LLM возвращает только критериальную оценку
            # Итоговую оценку (overall_grade) выставляет ТОЛЬКО преподаватель
            criteria = result.get("criteria", [])
            overall_comment = result.get("overall_comment", "")

            return {
                "criteria": criteria,
                "overall_comment": overall_comment
            }

        except Exception as e:
            logger.error(f"Failed to check answer: {e}")
            raise


answer_check_service = AnswerCheckService()