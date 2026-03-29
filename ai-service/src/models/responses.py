from pydantic import BaseModel
from typing import List


class GeneratedQuestion(BaseModel):
    text: str
    expected_keywords: List[str]
    difficulty: str
    focus_area: str = "теоретический"


class GenerateQuestionsResponse(BaseModel):
    session_id: str
    questions: List[GeneratedQuestion]


class IndexLessonsResponse(BaseModel):
    course_id: str
    lessons_indexed: int
    status: str = "success"


class HealthResponse(BaseModel):
    status: str
    ollama_connected: bool
    chromadb_connected: bool
