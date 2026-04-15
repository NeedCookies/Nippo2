import { IconClipboardCheck, IconCheck } from "@tabler/icons-react";
import type { QuestionDto } from "../../../../shared/types";

interface OpenEndedQuestionProps {
  question: QuestionDto;
  answer: string;
  result?: {
    userAnswer: string;
    isGraded: boolean;
    grade?: number;
    gradedAt?: string;
  };
  onAnswerChange: (questionId: string, answer: string) => void;
  onSubmit: () => void;
  submitting: boolean;
}

export function OpenEndedQuestion({
  question,
  answer,
  result,
  onAnswerChange,
  onSubmit,
  submitting,
}: OpenEndedQuestionProps) {
  const hasAnswer = !!result?.userAnswer;
  const isGraded = result?.isGraded;
  const grade = result?.grade;

  return (
    <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden">
      <div className="p-6">
        <div className="mb-4 px-3 py-2 bg-amber-50 border border-amber-200 rounded-lg">
          <p className="text-sm font-medium text-amber-800">
            Это вопрос с открытым ответом. Ваш ответ будет проверен автором
            курса вручную.
          </p>
        </div>
        <p className="text-lg text-gray-700 leading-relaxed break-words break-all">
          {question.questionText}
        </p>
        {question.rightAnswer && (
          <div className="mt-4 p-4 bg-green-50 border border-green-200 rounded-lg">
            <p className="text-sm font-medium text-green-800">
              Рекомендуемый ответ: {question.rightAnswer}
            </p>
          </div>
        )}
      </div>

      {/* Waiting for review */}
      {hasAnswer && !isGraded && (
        <div className="border-t bg-amber-50">
          <div className="px-6 py-4 flex items-start gap-3 text-amber-700">
            <IconClipboardCheck className="w-6 h-6 flex-shrink-0 mt-0.5" />
            <div>
              <p className="font-medium">Ответ отправлен на проверку</p>
              <p className="text-sm mt-1">
                Автор курса проверит ваш ответ и выставит оценку.
              </p>
            </div>
          </div>
          <div className="px-6 pb-4">
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Ваш ответ
            </label>
            <div className="p-4 bg-white border border-amber-200 rounded-lg text-gray-700 whitespace-pre-wrap">
              {result.userAnswer}
            </div>
          </div>
        </div>
      )}

      {/* Graded */}
      {isGraded && grade !== undefined && (
        <div className={`border-t ${grade >= 3 ? "bg-green-50" : "bg-red-50"}`}>
          <div
            className={`px-6 py-4 flex items-start gap-3 ${grade >= 3 ? "text-green-700" : "text-red-700"}`}
          >
            <IconCheck className="w-6 h-6 flex-shrink-0 mt-0.5" />
            <div>
              <p className="font-medium">Ваш ответ проверен</p>
              <p className="text-sm mt-1">
                Оценка: {grade} ({grade >= 3 ? "Зачтено" : "Не зачтено"})
                {result.gradedAt && (
                  <span className="block text-xs mt-1 opacity-75">
                    Проверено:{" "}
                    {new Date(result.gradedAt).toLocaleDateString("ru-RU")}
                  </span>
                )}
              </p>
            </div>
          </div>
          <div className="px-6 pb-4">
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Ваш ответ
            </label>
            <div
              className={`p-4 border rounded-lg whitespace-pre-wrap ${grade >= 3 ? "bg-white border-green-200 text-gray-700" : "bg-white border-red-200 text-gray-700"}`}
            >
              {result.userAnswer}
            </div>
          </div>
        </div>
      )}

      {/* Input and Submit */}
      {!hasAnswer && (
        <div className="px-6 py-4 border-t border-gray-100 bg-gray-50">
          <label className="block text-sm font-medium text-gray-700 mb-2">
            Ваш ответ
          </label>
          <textarea
            value={answer}
            onChange={(e) => onAnswerChange(question.id, e.target.value)}
            placeholder="Введите ваш ответ..."
            className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-purple-500 focus:border-purple-500 transition-colors resize-none"
            rows={4}
          />
          <button
            onClick={onSubmit}
            disabled={submitting || !answer?.trim()}
            className="mt-4 w-full px-6 py-3 bg-amber-600 text-white font-medium rounded-lg hover:bg-amber-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {submitting ? "Отправка..." : "Отправить ответ на проверку"}
          </button>
        </div>
      )}
    </div>
  );
}
