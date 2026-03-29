import logging
from typing import List, Optional

import chromadb
from chromadb.config import Settings as ChromaSettings

from src.config import settings

logger = logging.getLogger(__name__)


class ChromaDbService:
    COLLECTION_NAME = "lessons"

    def __init__(self):
        self._client: Optional[chromadb.PersistentClient] = None

    @property
    def client(self) -> chromadb.PersistentClient:
        if self._client is None:
            self._client = chromadb.PersistentClient(
                path="/chroma/chroma",
                settings=ChromaSettings(
                    anonymized_telemetry_ops=False,
                    allow_reset=True
                )
            )
        return self._client

    def is_connected(self) -> bool:
        try:
            _ = self.client.get_collection(self.COLLECTION_NAME)
            return True
        except Exception:
            return True

    def get_or_create_collection(self):
        return self.client.get_or_create_collection(
            name=self.COLLECTION_NAME,
            metadata={"description": "Indexed lessons for RAG"}
        )

    def index_lessons(
        self,
        course_id: str,
        lessons: List[dict]
    ) -> int:
        """Index lessons for a course. Replaces existing index for this course."""
        collection = self.get_or_create_collection()

        existing = self.get_course_lesson_ids(course_id)
        if existing:
            collection.delete(ids=existing)
            logger.info(f"Deleted {len(existing)} existing documents for course {course_id}")

        if not lessons:
            return 0

        documents = []
        metadatas = []
        ids = []

        for lesson in lessons:
            doc_id = f"{course_id}_{lesson['lesson_id']}"
            documents.append(f"{lesson['title']}\n\n{lesson['content']}")
            metadatas.append({
                "course_id": course_id,
                "lesson_id": lesson["lesson_id"],
                "title": lesson["title"]
            })
            ids.append(doc_id)

        collection.add(
            documents=documents,
            metadatas=metadatas,
            ids=ids
        )

        logger.info(f"Indexed {len(lessons)} lessons for course {course_id}")
        return len(lessons)

    def get_course_lesson_ids(self, course_id: str) -> List[str]:
        """Get all document IDs for a course."""
        try:
            collection = self.get_or_create_collection()
            results = collection.get(
                where={"course_id": course_id}
            )
            return results.get("ids", [])
        except Exception:
            return []

    def delete_course_index(self, course_id: str) -> bool:
        """Delete all documents for a course."""
        ids = self.get_course_lesson_ids(course_id)
        if not ids:
            return False

        collection = self.get_or_create_collection()
        collection.delete(ids=ids)
        logger.info(f"Deleted {len(ids)} documents for course {course_id}")
        return True

    def search_relevant(
        self,
        query: str,
        course_id: str,
        top_k: int = 5
    ) -> List[dict]:
        """Search for relevant lesson chunks."""
        collection = self.get_or_create_collection()

        results = collection.query(
            query_texts=[query],
            where={"course_id": course_id},
            n_results=top_k
        )

        relevant = []
        if results.get("documents"):
            for i, doc in enumerate(results["documents"][0]):
                relevant.append({
                    "content": doc,
                    "lesson_id": results["metadatas"][0][i].get("lesson_id"),
                    "title": results["metadatas"][0][i].get("title")
                })

        return relevant

    def reset(self):
        """Reset the entire database."""
        self.client.reset()
        logger.warning("ChromaDB reset complete")


chromadb_service = ChromaDbService()
