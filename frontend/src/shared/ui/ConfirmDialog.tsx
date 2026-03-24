import { forwardRef, useImperativeHandle, useState, useRef, useEffect } from "react";
import { twMerge } from "tailwind-merge";
import { Button } from "./Button";

export interface ConfirmDialogRef {
  confirm: (options: ConfirmOptions) => Promise<boolean>;
}

export interface ConfirmOptions {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  variant?: "danger" | "warning" | "info";
}

interface ConfirmDialogProps {
  className?: string;
}

export const ConfirmDialog = forwardRef<ConfirmDialogRef, ConfirmDialogProps>(
  ({ className }, ref) => {
    const [isOpen, setIsOpen] = useState(false);
    const [options, setOptions] = useState<ConfirmOptions | null>(null);
    const resolveRef = useRef<((value: boolean) => void) | null>(null);

    useImperativeHandle(ref, () => ({
      confirm: (opts: ConfirmOptions) => {
        setOptions(opts);
        setIsOpen(true);
        return new Promise<boolean>((resolve) => {
          resolveRef.current = resolve;
        });
      },
    }));

    useEffect(() => {
      const handleEscape = (e: KeyboardEvent) => {
        if (e.key === "Escape" && isOpen) {
          handleCancel();
        }
      };
      document.addEventListener("keydown", handleEscape);
      return () => document.removeEventListener("keydown", handleEscape);
    }, [isOpen]);

    const handleConfirm = () => {
      setIsOpen(false);
      resolveRef.current?.(true);
    };

    const handleCancel = () => {
      setIsOpen(false);
      resolveRef.current?.(false);
    };

    if (!isOpen || !options) return null;

    const variants = {
      danger: {
        iconBg: "bg-red-100",
        iconText: "text-red-600",
        icon: "!",
        buttonVariant: "danger" as const,
      },
      warning: {
        iconBg: "bg-amber-100",
        iconText: "text-amber-600",
        icon: "!",
        buttonVariant: "warning" as const,
      },
      info: {
        iconBg: "bg-blue-100",
        iconText: "text-blue-600",
        icon: "?",
        buttonVariant: "primary" as const,
      },
    };

    const variantConfig = variants[options.variant || "info"];

    return (
      <div className="fixed inset-0 z-50 overflow-y-auto">
        <div className="flex min-h-full items-center justify-center p-4">
          <div
            className="fixed inset-0 bg-black/50 transition-opacity"
            onClick={handleCancel}
          />

          <div
            className={twMerge(
              "relative w-full max-w-md transform overflow-hidden rounded-2xl bg-white p-6 shadow-2xl transition-all",
              className
            )}
          >
            <div className="flex items-start gap-4">
              <div
                className={twMerge(
                  "flex h-12 w-12 shrink-0 items-center justify-center rounded-full",
                  variantConfig.iconBg
                )}
              >
                <span className={twMerge("text-2xl font-bold", variantConfig.iconText)}>
                  {variantConfig.icon}
                </span>
              </div>

              <div className="flex-1">
                <h3 className="text-lg font-semibold text-gray-900">
                  {options.title}
                </h3>
                <p className="mt-2 text-sm text-gray-500">{options.message}</p>
              </div>
            </div>

            <div className="mt-6 flex gap-3 justify-end">
              <Button variant="outline" onClick={handleCancel}>
                {options.cancelText || "Отмена"}
              </Button>
              <Button
                variant={variantConfig.buttonVariant === "warning" ? "warning" : "danger"}
                onClick={handleConfirm}
              >
                {options.confirmText || "Подтвердить"}
              </Button>
            </div>
          </div>
        </div>
      </div>
    );
  }
);

ConfirmDialog.displayName = "ConfirmDialog";
