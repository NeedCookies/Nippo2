import logging
from contextlib import asynccontextmanager

from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

from src.config import settings
from src.models import (
    GenerateQuestionsRequest,
    GenerateQuestionsResponse,
    IndexLessonRequest,
    IndexLessonsResponse,
    HealthResponse,
    CheckAnswerRequest,
    CheckAnswerResponse,
)
from src.services.ollama_service import ollama_service
from src.services.api_llm_service import api_llm_service
from src.services.chromadb_service import chromadb_service
from src.services.question_generator import question_generator_service
from src.services.answer_check_service import answer_check_service

logging.basicConfig(
    level=getattr(logging, settings.log_level),
    format="%(asctime)s - %(name)s - %(levelname)s - %(message)s"
)
logger = logging.getLogger(__name__)


def get_llm_service():
    if settings.llm_provider == "api":
        return api_llm_service
    return ollama_service


@asynccontextmanager
async def lifespan(app: FastAPI):
    logger.info(f"Starting AI Service with provider: {settings.llm_provider}")
    yield
    llm = get_llm_service()
    await llm.close()
    logger.info("AI Service stopped")


app = FastAPI(
    title="Nippo2 AI Service",
    description="Service for generating verification questions using LLM + RAG",
    version="1.0.0",
    lifespan=lifespan
)

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


@app.get("/api/v1/health", response_model=HealthResponse)
async def health_check():
    llm = get_llm_service()
    llm_ok = await llm.is_connected()
    chromadb_ok = chromadb_service.is_connected()

    return HealthResponse(
        status="healthy" if (llm_ok and chromadb_ok) else "degraded",
        ollama_connected=llm_ok,
        chromadb_connected=chromadb_ok
    )


@app.post("/api/v1/generate-questions", response_model=GenerateQuestionsResponse)
async def generate_questions(request: GenerateQuestionsRequest):
    """
    Generate verification questions based on:
    - Original question from author
    - Student's answer
    - Related lessons content
    """
    logger.info(f"Received generate-questions request for session {request.session_id}")

    result = await question_generator_service.generate_questions(request)

    logger.info(f"Generated {len(result.questions)} questions for session {result.session_id}")
    return result


@app.post("/api/v1/index-lessons", response_model=IndexLessonsResponse)
async def index_lessons(request: IndexLessonRequest):
    """
    Index lessons content into ChromaDB for RAG.
    Replaces existing index for the same course.
    """
    logger.info(f"Indexing {len(request.lessons)} lessons for course {request.course_id}")

    lessons_data = [
        {"lesson_id": l.lesson_id, "title": l.title, "content": l.content}
        for l in request.lessons
    ]

    count = chromadb_service.index_lessons(request.course_id, lessons_data)

    return IndexLessonsResponse(
        course_id=request.course_id,
        lessons_indexed=count
    )


@app.delete("/api/v1/index-lessons/{course_id}")
async def delete_course_index(course_id: str):
    """Delete indexed lessons for a course."""
    logger.info(f"Deleting index for course {course_id}")
    chromadb_service.delete_course_index(course_id)
    return {"status": "deleted", "course_id": course_id}


@app.post("/api/v1/check-answer", response_model=CheckAnswerResponse)
async def check_answer(request: CheckAnswerRequest):
    """
    Check student's answer using LLM with lesson context.
    Evaluates по 4 критериям: фактическая точность, полнота, отсутствие выдумки, понимание.
    """
    logger.info("Received check-answer request")

    lessons_content = [
        {"title": lesson.title, "content": lesson.content}
        for lesson in request.lessons_content
    ]

    result = await answer_check_service.check_answer(
        question_text=request.question_text,
        student_answer=request.student_answer,
        lessons_content=lessons_content
    )

    logger.info(f"Answer checked with overall grade: {result['overall_grade']}")
    return CheckAnswerResponse(
        overall_grade=result["overall_grade"],
        criteria=result["criteria"],
        overall_comment=result["overall_comment"]
    )


if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)
