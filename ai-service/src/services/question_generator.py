import uuid
import json
import logging
from typing import List

from src.config import settings
from src.services.ollama_service import ollama_service
from src.services.api_llm_service import api_llm_service
from src.services.chromadb_service import chromadb_service
from src.prompts.question_prompts import SYSTEM_PROMPT, build_generation_prompt
from src.models.requests import GenerateQuestionsRequest
from src.models.responses import GenerateQuestionsResponse, GeneratedQuestion

logger = logging.getLogger(__name__)


def get_llm_service():
    if settings.llm_provider == "api":
        return api_llm_service
    return ollama_service


class QuestionGeneratorService:
    async def generate_questions(
        self,
        request: GenerateQuestionsRequest
    ) -> GenerateQuestionsResponse:
        """Generate verification questions based on context."""
        session_id = request.session_id or str(uuid.uuid4())

        logger.info(f"Generating {request.count} questions for session {session_id}")

        lessons_for_context = [
            {"title": lesson.title, "content": lesson.content, "lesson_id": lesson.lesson_id}
            for lesson in request.lessons_content
        ]

        if lessons_for_context:
            context_query = (
                f"{request.question_text}\n\n{request.student_answer}\n\n"
                + "\n\n".join(l["content"][:500] for l in lessons_for_context[:2])
            )
            relevant = chromadb_service.search_relevant(
                query=context_query,
                course_id="current",
                top_k=3
            )
            if relevant:
                lessons_for_context = relevant + lessons_for_context[:3]

        prompt = build_generation_prompt(
            question_text=request.question_text,
            student_answer=request.student_answer,
            lessons_content=lessons_for_context,
            count=request.count,
            difficulty=request.difficulty
        )

        try:
            llm = get_llm_service()
            result = await llm.generate_json(
                prompt=prompt,
                system=SYSTEM_PROMPT
            )

            questions = []
            for q in result.get("questions", []):
                questions.append(GeneratedQuestion(
                    text=q.get("text", ""),
                    expected_keywords=q.get("expected_keywords", []),
                    difficulty=q.get("difficulty", request.difficulty),
                    focus_area=q.get("focus_area", "теоретический")
                ))

            if len(questions) < request.count:
                logger.warning(
                    f"Generated {len(questions)} questions, expected {request.count}"
                )

            return GenerateQuestionsResponse(
                session_id=session_id,
                questions=questions
            )

        except Exception as e:
            logger.error(f"Failed to generate questions: {e}")
            raise


question_generator_service = QuestionGeneratorService()
