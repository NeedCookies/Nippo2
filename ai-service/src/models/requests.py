from pydantic import BaseModel, Field
from typing import List, Optional


class LessonContent(BaseModel):
    lesson_id: str
    title: str
    content: str


class GenerateQuestionsRequest(BaseModel):
    question_text: str = Field(..., description="Текст исходного вопроса автора")
    student_answer: str = Field(..., description="Ответ студента на вопрос")
    lessons_content: List[LessonContent] = Field(
        default_factory=list, description="Список уроков с контентом"
    )
    count: int = Field(default=5, ge=3, le=10, description="Количество вопросов для генерации")
    difficulty: str = Field(
        default="medium", description="Сложность: easy, medium, hard"
    )
    session_id: Optional[str] = Field(default=None, description="ID сессии верификации")


class IndexLessonRequest(BaseModel):
    course_id: str
    lessons: List[LessonContent]


class CheckAnswerRequest(BaseModel):
    question_text: str = Field(..., description="Текст вопроса автора")
    student_answer: str = Field(..., description="Ответ студента")
    lessons_content: List[LessonContent] = Field(
        default_factory=list, description="Список уроков с контентом"
    )
