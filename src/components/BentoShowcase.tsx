import { useState, useEffect } from 'react';
import { motion, useReducedMotion } from 'motion/react';
import {
  Timer,
  Cpu,
  Shield,
  Sparkles,
  Play,
  Pause,
  RotateCcw,
  Webhook,
  Calendar,
} from 'lucide-react';

const PROVIDERS = ['OpenAI', 'Anthropic', 'Gemini', 'Local (Ollama)', 'OpenRouter'] as const;

export default function BentoShowcase() {
  const shouldReduceMotion = useReducedMotion();
  const [seconds, setSeconds] = useState(25 * 60);
  const [running, setRunning] = useState(false);
  const [activeProvider, setActiveProvider] = useState<string>('Gemini');

  useEffect(() => {
    if (!running) return;
    const id = window.setInterval(() => {
      setSeconds((s) => (s > 0 ? s - 1 : 0));
    }, 1000);
    return () => window.clearInterval(id);
  }, [running]);

  const mins = String(Math.floor(seconds / 60)).padStart(2, '0');
  const secs = String(seconds % 60).padStart(2, '0');

  return (
    <div className="grid gap-5 md:grid-cols-6">
      {/* Card 1: Interactive Focus Timer */}
      <motion.div
        initial={shouldReduceMotion ? false : { opacity: 1, y: 16 }}
        whileInView={{ opacity: 1, y: 0 }}
        viewport={{ once: true, amount: 0.2 }}
        transition={{ duration: 0.4 }}
        className="glass-panel group relative overflow-hidden rounded-2xl p-6 md:col-span-2"
      >
        <div className="flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-[#22d3ee]">
          <Timer className="h-4 w-4" />
          <span>Focus Timer</span>
        </div>
        <div className="mt-4 font-mono text-4xl font-bold tracking-tight text-white">
          {mins}:{secs}
        </div>
        <p className="mt-1 text-xs text-zinc-400">Built-in 15m–60m sessions &amp; weekly tracker</p>
        <div className="mt-4 flex items-center gap-2">
          <button
            type="button"
            onClick={() => setRunning((r) => !r)}
            className="inline-flex items-center gap-1.5 rounded-lg bg-[#6d5dfc] px-3 py-1.5 text-xs font-semibold text-white transition-colors hover:bg-[#5b4be6]"
          >
            {running ? <Pause className="h-3.5 w-3.5" /> : <Play className="h-3.5 w-3.5" />}
            {running ? 'Pause' : 'Start'}
          </button>
          <button
            type="button"
            onClick={() => {
              setRunning(false);
              setSeconds(25 * 60);
            }}
            aria-label="Reset focus timer"
            className="inline-flex items-center rounded-lg border border-white/10 bg-white/5 p-1.5 text-zinc-300 transition-colors hover:bg-white/10"
          >
            <RotateCcw className="h-3.5 w-3.5" />
          </button>
        </div>
      </motion.div>

      {/* Card 2: Smart Model Routing */}
      <motion.div
        initial={shouldReduceMotion ? false : { opacity: 1, y: 16 }}
        whileInView={{ opacity: 1, y: 0 }}
        viewport={{ once: true, amount: 0.2 }}
        transition={{ duration: 0.4, delay: 0.05 }}
        className="glass-panel rounded-2xl p-6 md:col-span-4"
      >
        <div className="flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-[#6d5dfc]">
          <Cpu className="h-4 w-4" />
          <span>BYOK, Gateways &amp; Auto-Routing</span>
        </div>
        <h3 className="mt-3 text-xl font-semibold text-white">
          Every model, one unified workspace.
        </h3>
        <p className="mt-1.5 text-sm text-zinc-400">
          Connect your own API keys, OpenRouter, Vercel, or local models with automatic fallback
          routing and daily spending budgets.
        </p>
        <div className="mt-5 flex flex-wrap gap-2">
          {PROVIDERS.map((p) => (
            <button
              key={p}
              type="button"
              onClick={() => setActiveProvider(p)}
              className={`rounded-lg border px-3 py-1.5 text-xs font-medium transition-colors ${
                activeProvider === p
                  ? 'border-[#22d3ee]/60 bg-[#22d3ee]/15 text-white'
                  : 'border-white/10 bg-white/5 text-zinc-300 hover:bg-white/10'
              }`}
            >
              {p}
            </button>
          ))}
        </div>
      </motion.div>

      {/* Card 3: Blub Offline */}
      <motion.div
        initial={shouldReduceMotion ? false : { opacity: 1, y: 16 }}
        whileInView={{ opacity: 1, y: 0 }}
        viewport={{ once: true, amount: 0.2 }}
        transition={{ duration: 0.4, delay: 0.1 }}
        className="glass-panel rounded-2xl p-6 md:col-span-2"
      >
        <div className="flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-emerald-400">
          <Sparkles className="h-4 w-4" />
          <span>Blub Offline</span>
        </div>
        <h3 className="mt-3 text-lg font-semibold text-white">Works without internet</h3>
        <p className="mt-1.5 text-sm text-zinc-400">
          Your built-in assistant lives inside Ivo for offline help, tours, and local actions.
        </p>
      </motion.div>

      {/* Card 4: Webhooks & Calendar */}
      <motion.div
        initial={shouldReduceMotion ? false : { opacity: 1, y: 16 }}
        whileInView={{ opacity: 1, y: 0 }}
        viewport={{ once: true, amount: 0.2 }}
        transition={{ duration: 0.4, delay: 0.15 }}
        className="glass-panel rounded-2xl p-6 md:col-span-2"
      >
        <div className="flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-sky-400">
          <Webhook className="h-4 w-4" />
          <span>Webhooks &amp; Calendar</span>
        </div>
        <h3 className="mt-3 text-lg font-semibold text-white">Slack, Discord &amp; Briefings</h3>
        <p className="mt-1.5 text-sm text-zinc-400">
          Push morning briefings and reminders to Slack or Discord, and track dev tasks on your
          calendar.
        </p>
      </motion.div>

      {/* Card 5: Privacy & App Lock */}
      <motion.div
        initial={shouldReduceMotion ? false : { opacity: 1, y: 16 }}
        whileInView={{ opacity: 1, y: 0 }}
        viewport={{ once: true, amount: 0.2 }}
        transition={{ duration: 0.4, delay: 0.2 }}
        className="glass-panel rounded-2xl p-6 md:col-span-2"
      >
        <div className="flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-amber-400">
          <Shield className="h-4 w-4" />
          <span>Privacy &amp; App Lock</span>
        </div>
        <h3 className="mt-3 text-lg font-semibold text-white">See what leaves your PC</h3>
        <p className="mt-1.5 text-sm text-zinc-400">
          Transparent activity log, PIN/password auto-lock, and Portal P2P messaging.
        </p>
      </motion.div>
    </div>
  );
}
