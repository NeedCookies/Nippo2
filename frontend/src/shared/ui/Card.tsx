import { forwardRef } from "react";
import { twMerge } from "tailwind-merge";
import type { HTMLAttributes } from "react";

interface CardProps extends HTMLAttributes<HTMLDivElement> {
  withBlur?: boolean;
}

export const Card = forwardRef<HTMLDivElement, CardProps>(
  ({ className, children, withBlur = true, ...props }, ref) => {
    return (
      <div
        ref={ref}
        className={twMerge(
          "max-w-md w-full space-y-8 rounded-2xl shadow-xl p-8 border border-white/20",
          withBlur && "bg-white/80 backdrop-blur-lg",
          className,
        )}
        {...props}
      >
        {children}
      </div>
    );
  },
);

Card.displayName = "Card";
