import type { ButtonHTMLAttributes, ReactNode } from "react";

export const inputClass =
  "block w-full rounded-md border border-slate-300 bg-white px-3 py-2 text-base text-ink shadow-xs placeholder:text-slate-400 aria-invalid:border-red-600 disabled:bg-slate-100 disabled:text-slate-500";

export function PageHeader({ title, children }: { title: string; children?: ReactNode }) {
  return (
    <div className="mb-8 max-w-2xl">
      <h1 className="text-2xl font-semibold tracking-tight sm:text-3xl">{title}</h1>
      {children && <p className="mt-2 text-slate-600">{children}</p>}
    </div>
  );
}

export function Card({ children, className = "" }: { children: ReactNode; className?: string }) {
  return <section className={`rounded-lg border border-slate-200 bg-white p-5 sm:p-6 ${className}`}>{children}</section>;
}

interface FieldProps {
  id: string;
  label: string;
  error?: string;
  hint?: string;
  children: ReactNode;
}

// rótulo, dica e erro de um campo. O campo aponta para a dica e o erro com aria-describedby (ver describedBy)
export function Field({ id, label, error, hint, children }: FieldProps) {
  return (
    <div>
      <label htmlFor={id} className="mb-1.5 block text-sm font-medium">
        {label}
      </label>
      {children}
      {hint && (
        <p id={`${id}-dica`} className="mt-1.5 text-sm text-slate-600">
          {hint}
        </p>
      )}
      <FieldError id={`${id}-erro`} message={error} />
    </div>
  );
}

export function FieldError({ id, message }: { id: string; message?: string }) {
  if (!message) return null;
  return (
    <p id={id} role="alert" className="mt-1.5 text-sm font-medium text-red-700">
      {message}
    </p>
  );
}

// atributos de acessibilidade do campo: liga o input à dica e à mensagem de erro
export function describedBy(id: string, options: { error?: string; hint?: boolean }) {
  const ids = [options.hint ? `${id}-dica` : null, options.error ? `${id}-erro` : null].filter(Boolean);
  return {
    id,
    "aria-invalid": options.error ? true : undefined,
    "aria-describedby": ids.length > 0 ? ids.join(" ") : undefined,
  } as const;
}

// o "R$" fica fora do campo; dentro vai só o número com a máscara
export function MoneyInput({ children }: { children: ReactNode }) {
  return (
    <div className="flex items-stretch">
      <span className="inline-flex items-center rounded-l-md border border-r-0 border-slate-300 bg-slate-50 px-3 text-sm text-slate-600">
        R$
      </span>
      <div className="flex-1 [&_input]:rounded-l-none [&_input]:text-right [&_input]:tabular-nums">{children}</div>
    </div>
  );
}

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: "primary" | "secondary" | "danger";
  busy?: boolean;
}

export function Button({ variant = "primary", busy = false, className = "", children, ...props }: ButtonProps) {
  const styles = {
    primary: "bg-accent text-white hover:bg-accent-strong",
    secondary: "border border-slate-300 bg-white text-ink hover:bg-slate-50",
    danger: "border border-red-300 bg-white text-red-800 hover:bg-red-50",
  }[variant];
  return (
    <button
      {...props}
      disabled={props.disabled || busy}
      className={`inline-flex items-center justify-center rounded-md px-4 py-2 text-sm font-semibold transition-colors disabled:cursor-not-allowed disabled:opacity-60 ${styles} ${className}`}
    >
      {children}
    </button>
  );
}

export function Notice({ tone, children }: { tone: "error" | "success" | "info" | "warn"; children: ReactNode }) {
  const styles = {
    error: "border-red-300 bg-red-50 text-red-900",
    success: "border-emerald-300 bg-emerald-50 text-emerald-900",
    info: "border-slate-300 bg-slate-50 text-slate-700",
    warn: "border-amber-300 bg-amber-50 text-amber-900",
  }[tone];
  return (
    <div role={tone === "error" ? "alert" : "status"} className={`rounded-md border px-4 py-3 text-sm ${styles}`}>
      {children}
    </div>
  );
}

export function Tag({ children, tone = "neutral" }: { children: ReactNode; tone?: "neutral" | "accent" | "warn" | "bad" }) {
  const styles = {
    neutral: "bg-slate-100 text-slate-800 ring-slate-300",
    accent: "bg-accent-soft text-accent-strong ring-blue-200",
    warn: "bg-amber-100 text-amber-900 ring-amber-300",
    bad: "bg-red-100 text-red-900 ring-red-300",
  }[tone];
  return (
    <span className={`inline-flex rounded-full px-2.5 py-0.5 text-xs font-semibold ring-1 ring-inset ${styles}`}>
      {children}
    </span>
  );
}

export function TableWrap({ children }: { children: ReactNode }) {
  return <div className="overflow-x-auto rounded-lg border border-slate-200 bg-white">{children}</div>;
}

export const thClass = "px-4 py-2.5 text-left text-xs font-semibold uppercase tracking-wide text-slate-600";
export const tdClass = "px-4 py-2.5 align-top text-sm";
