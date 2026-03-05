import { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import { useAuthStore } from "../../store/auth.store";
import { Button } from "../../../shared/ui/Button";
import { Input } from "../../../shared/ui/Input";
import { Card } from "../../../shared/ui/Card";
import { ErrorMessage } from "../../../shared/ui/ErrorMessage";
import type { RegisterRequest } from "../../../shared/types";

export const RegisterForm = () => {
  const navigate = useNavigate();
  const { register, isLoading, error, clearError } = useAuthStore();
  const [formData, setFormData] = useState<RegisterRequest>({
    email: "",
    password: "",
    firstName: "",
    lastName: "",
    nickname: "",
  });

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearError();
    try {
      await register(formData);
      navigate("/login");
    } catch {
      // Ошибка уже обработана в store
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData((prev) => ({
      ...prev,
      [e.target.name]: e.target.value,
    }));
  };

  return (
    <Card>
      <div>
        <h2 className="mt-6 text-center text-3xl font-extrabold text-gray-900">
          Создать аккаунт
        </h2>
        <p className="mt-2 text-center text-sm text-gray-600">
          Или{" "}
          <Link
            to="/login"
            className="font-medium text-indigo-600 hover:text-indigo-500 transition-colors"
          >
            войти в существующий
          </Link>
        </p>
      </div>

      {error && <ErrorMessage message={error} />}

      <form className="mt-8 space-y-6" onSubmit={handleSubmit}>
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <Input
              name="firstName"
              label="Имя"
              value={formData.firstName}
              onChange={handleChange}
              placeholder="Иван"
              required
            />
            <Input
              name="lastName"
              label="Фамилия"
              value={formData.lastName}
              onChange={handleChange}
              placeholder="Петров"
              required
            />
          </div>

          <Input
            name="nickname"
            label="Никнейм"
            value={formData.nickname}
            onChange={handleChange}
            placeholder="@username"
            required
          />

          <Input
            name="email"
            label="Email"
            type="email"
            value={formData.email}
            onChange={handleChange}
            placeholder="example@mail.com"
            autoComplete="email"
            required
          />

          <Input
            name="password"
            label="Пароль"
            type="password"
            value={formData.password}
            onChange={handleChange}
            placeholder="••••••••"
            autoComplete="new-password"
            required
          />
        </div>

        <Button type="submit" isLoading={isLoading} fullWidth>
          Зарегистрироваться
        </Button>

        <div className="flex items-center justify-center space-x-2 text-sm text-gray-600">
          <svg
            className="h-4 w-4"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z"
            />
          </svg>
          <span>Ваши данные в безопасности</span>
        </div>
      </form>
    </Card>
  );
};
