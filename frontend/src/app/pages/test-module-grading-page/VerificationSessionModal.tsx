import { useState } from "react";
import { IconX, IconBrain, IconSparkles } from "@tabler/icons-react";
import type { DifficultyLevel } from "../../../shared/api/verification-session.service";

interface VerificationSessionModalProps {
  isOpen: boolean;
  onClose: () => void;
  onCreateSession: (
    questionsCount: number,
    difficulty: DifficultyLevel,
  ) => Promise<void>;
  isCreating: boolean;
}

const DIFFICULTY_OPTIONS: {
  value: DifficultyLevel;
  label: string;
  description: string;
  borderColor: string;
  bgColor: string;
  textColor: string;
  dotColor: string;
}[] = [
  {
    value: "easy",
    label: "Лёгкий",
    description: "Простые вопросы на базовое понимание",
    borderColor: "border-emerald-500",
    bgColor: "bg-emerald-50",
    textColor: "text-emerald-700",
    dotColor: "bg-emerald-500",
  },
  {
    value: "medium",
    label: "Средний",
    description: "Вопросы на понимание и применение",
    borderColor: "border-amber-500",
    bgColor: "bg-amber-50",
    textColor: "text-amber-700",
    dotColor: "bg-amber-500",
  },
  {
    value: "hard",
    label: "Сложный",
    description: "Вопросы на анализ и синтез знаний",
    borderColor: "border-red-500",
    bgColor: "bg-red-50",
    textColor: "text-red-700",
    dotColor: "bg-red-500",
  },
];

const QUESTIONS_COUNT_OPTIONS = [3, 4, 5, 6, 7, 8, 9, 10];

export function VerificationSessionModal({
  isOpen,
  onClose,
  onCreateSession,
  isCreating,
}: VerificationSessionModalProps) {
  const [questionsCount, setQuestionsCount] = useState(5);
  const [difficulty, setDifficulty] = useState<DifficultyLevel>("medium");

  const handleCreate = async () => {
    await onCreateSession(questionsCount, difficulty);
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 bg-black/50 backdrop-blur-sm z-50 flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-2xl max-w-lg w-full overflow-hidden">
        {/* Header */}
        <div className="px-6 py-4 border-b border-gray-100 flex items-center justify-between">
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 bg-gradient-to-br from-violet-500 to-purple-500 rounded-lg flex items-center justify-center">
              <IconBrain className="w-5 h-5 text-white" />
            </div>
            <div>
              <h3 className="text-lg font-semibold text-gray-900">
                ИИ-проверка знаний
              </h3>
              <p className="text-xs text-gray-500">
                Генерация вопросов на основе ответа студента
              </p>
            </div>
          </div>
          <button
            onClick={onClose}
            className="p-2 text-gray-400 hover:text-gray-600 hover:bg-gray-100 rounded-lg transition-colors"
          >
            <IconX className="w-5 h-5" />
          </button>
        </div>

        {/* Content */}
        <div className="p-6 space-y-6">
          {/* Description */}
          <div className="p-4 bg-violet-50 border border-violet-100 rounded-xl">
            <div className="flex items-start gap-3">
              <IconSparkles className="w-5 h-5 text-violet-600 flex-shrink-0 mt-0.5" />
              <div className="text-sm text-violet-900">
                <p className="font-medium mb-1">Как это работает:</p>
                <ul className="space-y-1 text-violet-700">
                  <li>• ИИ проанализирует ответ студента</li>
                  <li>• Изучит связанные уроки</li>
                  <li>• Сгенерирует персонализированные вопросы</li>
                  <li>• Проверит глубину понимания темы</li>
                </ul>
              </div>
            </div>
          </div>

          {/* Questions Count */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-3">
              Количество вопросов
            </label>
            <div className="flex flex-wrap gap-2">
              {QUESTIONS_COUNT_OPTIONS.map((count) => (
                <button
                  key={count}
                  onClick={() => setQuestionsCount(count)}
                  className={`px-4 py-2 rounded-lg text-sm font-medium transition-all ${
                    questionsCount === count
                      ? "bg-violet-600 text-white shadow-md shadow-violet-200"
                      : "bg-gray-100 text-gray-700 hover:bg-gray-200"
                  }`}
                >
                  {count}
                </button>
              ))}
            </div>
          </div>

          {/* Difficulty */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-3">
              Сложность вопросов
            </label>
            <div className="space-y-2">
              {DIFFICULTY_OPTIONS.map((option) => (
                <button
                  key={option.value}
                  onClick={() => setDifficulty(option.value)}
                  className={`w-full p-3 rounded-xl border-2 text-left transition-all ${
                    difficulty === option.value
                      ? `${option.borderColor} ${option.bgColor}`
                      : "border-gray-200 hover:border-gray-300"
                  }`}
                >
                  <div className="flex items-center gap-3">
                    <div
                      className={`w-4 h-4 rounded-full border-2 flex items-center justify-center ${
                        difficulty === option.value
                          ? `${option.borderColor} ${option.dotColor}`
                          : "border-gray-300"
                      }`}
                    >
                      {difficulty === option.value && (
                        <div className="w-2 h-2 rounded-full bg-white" />
                      )}
                    </div>
                    <div className="flex-1">
                      <p className="font-medium text-gray-900">
                        {option.label}
                      </p>
                      <p className="text-xs text-gray-500">
                        {option.description}
                      </p>
                    </div>
                  </div>
                </button>
              ))}
            </div>
          </div>
        </div>

        {/* Footer */}
        <div className="px-6 py-4 border-t border-gray-100 flex items-center justify-end gap-3">
          <button
            onClick={onClose}
            className="px-4 py-2 text-gray-700 hover:bg-gray-100 rounded-lg font-medium transition-colors"
          >
            Отмена
          </button>
          <button
            onClick={handleCreate}
            disabled={isCreating}
            className="px-6 py-2 bg-gradient-to-r from-violet-600 to-purple-600 hover:from-violet-700 hover:to-purple-700 text-white rounded-lg font-medium transition-all disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2 shadow-md shadow-violet-200"
          >
            {isCreating ? (
              <>
                <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                Генерация...
              </>
            ) : (
              <>
                <IconSparkles className="w-4 h-4" />
                Создать сессию
              </>
            )}
          </button>
        </div>
      </div>
    </div>
  );
}
