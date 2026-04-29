import { IconCheck, IconX } from "@tabler/icons-react";
import type { QuestionDto } from "../../../../shared/types";

interface RegularQuestionProps {
  question: QuestionDto;
  answer: string;
  result?: {
    isCorrect: boolean;
    remainingAttempts: number;
    userAnswer: string;
  };
  onAnswerChange: (questionId: string, answer: string) => void;
  onSubmit: () => void;
  submitting: boolean;
}

export function RegularQuestion({
  question,
  answer,
  result,
  onAnswerChange,
  onSubmit,
  submitting,
}: RegularQuestionProps) {
  const isAnswered = !!result;
  const isCorrect = result?.isCorrect;
  const remainingAttempts = result?.remainingAttempts ?? 0;
  const canSubmit = !isAnswered || (remainingAttempts > 0 && !isCorrect);

  return (
    <div className="bg-white rounded-2xl shadow-lg border border-gray-100 overflow-hidden">
      <div className="p-6">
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

      {/* Answered Correctly */}
      {isAnswered && isCorrect && (
        <div className="border-t bg-green-50">
          <div className="px-6 py-4 flex items-start gap-3 text-green-700">
            <IconCheck className="w-6 h-6 flex-shrink-0 mt-0.5" />
            <div>
              <p className="font-medium">Правильный ответ!</p>
              <p className="text-sm mt-1">Вы ответили верно.</p>
            </div>
          </div>
          <div className="px-6 pb-4">
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Ваш ответ
            </label>
            <div className="p-4 bg-white border border-green-200 rounded-lg text-gray-700 whitespace-pre-wrap">
              {result.userAnswer}
            </div>
          </div>
        </div>
      )}

      {/* Answered Incorrectly with attempts remaining */}
      {isAnswered && !isCorrect && remainingAttempts > 0 && (
        <div className="px-6 py-4 border-t bg-red-50">
          <div className="flex items-start gap-3 text-red-700">
            <IconX className="w-6 h-6 flex-shrink-0 mt-0.5" />
            <div>
              <p className="font-medium">Неправильный ответ</p>
              <p className="text-sm mt-1">
                Осталось попыток: {remainingAttempts}
              </p>
            </div>
          </div>
        </div>
      )}

      {/* Attempts exhausted */}
      {isAnswered && !isCorrect && remainingAttempts === 0 && (
        <div className="border-t border-gray-100 bg-gray-50">
          <div className="px-6 py-4">
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Ваш ответ
            </label>
            <div className="p-4 bg-white border border-gray-200 rounded-lg text-gray-600 whitespace-pre-wrap">
              {result.userAnswer}
            </div>
          </div>
          <div className="px-6 pb-4">
            <p className="p-4 bg-yellow-50 border border-yellow-200 rounded-lg text-yellow-800 text-sm">
              Лимит попыток исчерпан. Вы ответили неправильно и больше не можете
              отправлять ответы на этот вопрос.
            </p>
          </div>
        </div>
      )}

      {/* Input and Submit */}
      {canSubmit && (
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
            className="mt-4 w-full px-6 py-3 bg-purple-600 text-white font-medium rounded-lg hover:bg-purple-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {submitting ? "Отправка..." : "Отправить ответ"}
          </button>
        </div>
      )}
    </div>
  );
}
