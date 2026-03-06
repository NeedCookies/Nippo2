import { useState, useEffect } from 'react';
import { useProfileStore } from '../../../store/profile.store';
import { Button } from '../../../shared/ui/Button';
import { Input } from '../../../shared/ui/Input';
import { Card } from '../../../shared/ui/Card';
import { ErrorMessage } from '../../../shared/ui/ErrorMessage';
import type { UpdateProfileRequest } from '../../../shared/types';
import { IconUser, IconMail, IconAt } from '@tabler/icons-react';

export const ProfileForm = () => {
  const { profile, updateProfile, isLoading, error, clearError } = useProfileStore();
  const [formData, setFormData] = useState<UpdateProfileRequest>({
    firstName: '',
    lastName: '',
    nickname: '',
    email: '',
  });
  const [isEditing, setIsEditing] = useState(false);

  useEffect(() => {
    if (profile) {
      setFormData({
        firstName: profile.firstName || '',
        lastName: profile.lastName || '',
        nickname: profile.nickname || '',
        email: profile.email || '',
      });
    }
  }, [profile]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    clearError();
    try {
      await updateProfile(formData);
      setIsEditing(false);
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

  const handleCancel = () => {
    if (profile) {
      setFormData({
        firstName: profile.firstName || '',
        lastName: profile.lastName || '',
        nickname: profile.nickname || '',
        email: profile.email || '',
      });
    }
    setIsEditing(false);
  };

  if (!profile) {
    return null;
  }

  return (
    <Card className="max-w-2xl">
      <div>
        <div className="flex items-center gap-3 mb-6">
          <div className="inline-flex items-center justify-center w-12 h-12 bg-gradient-to-br from-indigo-500 to-purple-500 rounded-xl shadow-lg">
            <IconUser className="w-6 h-6 text-white" />
          </div>
          <div>
            <h2 className="text-2xl font-bold text-gray-900">Профиль</h2>
            <p className="text-sm text-gray-500">Личная информация</p>
          </div>
        </div>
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
              disabled={!isEditing}
              required
            />
            <Input
              name="lastName"
              label="Фамилия"
              value={formData.lastName}
              onChange={handleChange}
              placeholder="Петров"
              disabled={!isEditing}
              required
            />
          </div>

          <Input
            name="nickname"
            label="Никнейм"
            value={formData.nickname}
            onChange={handleChange}
            placeholder="@username"
            disabled={!isEditing}
            required
            icon={<IconAt className="w-5 h-5" />}
          />

          <Input
            name="email"
            label="Email"
            type="email"
            value={formData.email}
            onChange={handleChange}
            placeholder="example@mail.com"
            disabled={!isEditing}
            required
            icon={<IconMail className="w-5 h-5" />}
          />

          <div className="pt-4 border-t border-gray-200">
            <div className="flex items-center gap-2 text-sm text-gray-500">
              <span className="font-medium">Роль:</span>
              <span className="px-3 py-1 bg-indigo-100 text-indigo-700 rounded-full text-xs font-medium uppercase tracking-wide">
                {profile.role === 'Author' ? 'Автор курсов' : profile.role === 'Admin' ? 'Администратор' : 'Студент'}
              </span>
            </div>
          </div>
        </div>

        <div className="flex gap-3">
          {isEditing ? (
            <>
              <Button type="submit" isLoading={isLoading} fullWidth>
                Сохранить изменения
              </Button>
              <Button
                type="button"
                variant="outline"
                onClick={handleCancel}
                fullWidth
              >
                Отмена
              </Button>
            </>
          ) : (
            <Button
              type="button"
              onClick={() => setIsEditing(true)}
              fullWidth
            >
              Редактировать профиль
            </Button>
          )}
        </div>
      </form>
    </Card>
  );
};
