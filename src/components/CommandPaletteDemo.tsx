import { useState } from 'react';
import { motion, useReducedMotion } from 'motion/react';
import {
  MessageSquare,
  Code2,
  Sparkles,
  Zap,
  Lightbulb,
  ListChecks,
  Play,
  ShieldCheck,
  Globe,
  Send,
} from 'lucide-react';

type WorkspaceTab = 'chat' | 'code' | 'blub';

const MODE_PILLS = [
  { id: 'quick', label: 'Quick answer', icon: Zap },
  { id: 'deep', label: 'Think deeply', icon: Lightbulb },
  { id: 'plan', label: 'Plan first', icon: ListChecks },
  { id: 'auto', label: 'Autopilot', icon: Play },
  { id: 'safe', label: 'Safe review', icon: ShieldCheck },
  { id: 'research', label: 'Research', icon: Globe },
] as const;

const PRESET_PROMPTS = [
  {
    id: 'portal',
    label: 'How does Portal keep chats private?',
    reply:
      'Portal connects directly with your contacts for 1:1 and group chats—no third-party cloud routing required.',
  },
  {
    id: 'cli',
    label: 'What CLI tools does Ivo scan?',
    reply:
      'Scan this PC automatically detects Claude Code, Copilot CLI, and local Ollama models ready to use in Code Mode.',
  },
  {
    id: 'blub',
    label: 'What can Blub do offline?',
    reply:
      'Blub lives inside Ivo and works without internet—ask how any feature works or say "show me around" for a tour.',
  },
] as const;

export default function CommandPaletteDemo() {
  const [activeTab, setActiveTab] = useState<WorkspaceTab>('chat');
  const [activeMode, setActiveMode] = useState<string>('quick');
  const [activePromptId, setActivePromptId] = useState<string>(PRESET_PROMPTS[0].id);
  const shouldReduceMotion = useReducedMotion();
  const activePrompt = PRESET_PROMPTS.find((p) => p.id === activePromptId) ?? PRESET_PROMPTS[0];

  return (
    <motion.div
      initial={shouldReduceMotion ? false : { opacity: 1, y: 12 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.35, ease: 'easeOut' }}
      className="glass-panel mx-auto w-full max-w-3xl overflow-hidden rounded-2xl shadow-2xl shadow-black/60"
    >
      {/* Top window bar */}
      <div className="flex flex-wrap items-center justify-between gap-3 border-b border-white/10 bg-[#0d1017]/90 px-4 py-3">
        <div className="flex items-center gap-2">
          <span className="h-3 w-3 rotate-45 rounded-[2px] bg-gradient-to-br from-[#22d3ee] to-[#6d5dfc]" />
          <span className="text-xs font-semibold tracking-wide text-zinc-200">Ivo Workspace</span>
        </div>

        <div className="flex gap-1 rounded-lg bg-white/5 p-1">
          <button
            type="button"
            onClick={() => setActiveTab('chat')}
            className={`inline-flex items-center gap-1.5 rounded-md px-3 py-1 text-xs font-medium transition-colors ${
              activeTab === 'chat' ? 'bg-[#6d5dfc] text-white' : 'text-zinc-400 hover:text-white'
            }`}
          >
            <MessageSquare className="h-3.5 w-3.5" />
            Chat
          </button>
          <button
            type="button"
            onClick={() => setActiveTab('code')}
            className={`inline-flex items-center gap-1.5 rounded-md px-3 py-1 text-xs font-medium transition-colors ${
              activeTab === 'code' ? 'bg-[#6d5dfc] text-white' : 'text-zinc-400 hover:text-white'
            }`}
          >
            <Code2 className="h-3.5 w-3.5" />
            Code
          </button>
          <button
            type="button"
            onClick={() => setActiveTab('blub')}
            className={`inline-flex items-center gap-1.5 rounded-md px-3 py-1 text-xs font-medium transition-colors ${
              activeTab === 'blub' ? 'bg-[#6d5dfc] text-white' : 'text-zinc-400 hover:text-white'
            }`}
          >
            <Sparkles className="h-3.5 w-3.5" />
            Blub (Offline)
          </button>
        </div>
      </div>

      {/* Main preview body */}
      <div className="bg-[#0b0d14] p-6">
        {activeTab === 'chat' && (
          <div className="space-y-6">
            <div className="py-4 text-center">
              <div className="mx-auto mb-3 h-10 w-10 rotate-45 rounded-lg bg-gradient-to-br from-[#22d3ee] via-[#38bdf8] to-[#6d5dfc] shadow-lg shadow-[#22d3ee]/20" />
              <p className="text-lg font-semibold text-white">Pick a model and ask anything.</p>
              <p className="mt-1 text-xs text-zinc-400">
                Supports OpenAI, Anthropic, Gemini, local models &amp; CLI tools.
              </p>
            </div>

            {/* Mode pills */}
            <div className="flex flex-wrap justify-center gap-2">
              {MODE_PILLS.map(({ id, label, icon: Icon }) => (
                <button
                  key={id}
                  type="button"
                  onClick={() => setActiveMode(id)}
                  className={`inline-flex items-center gap-1.5 rounded-lg border px-2.5 py-1.5 text-xs font-medium transition-colors ${
                    activeMode === id
                      ? 'border-[#6d5dfc] bg-[#6d5dfc]/20 text-white'
                      : 'border-white/10 bg-white/5 text-zinc-300 hover:bg-white/10'
                  }`}
                >
                  <Icon className="h-3.5 w-3.5" />
                  {label}
                </button>
              ))}
            </div>
          </div>
        )}

        {activeTab === 'code' && (
          <div className="grid gap-3 sm:grid-cols-3">
            <div className="rounded-xl border border-white/10 bg-white/[0.03] p-3">
              <div className="mb-2 text-[11px] font-semibold uppercase tracking-wider text-zinc-400">
                Files · Chats · Git
              </div>
              <ul className="space-y-1.5 text-xs text-zinc-300">
                <li className="rounded bg-white/5 px-2 py-1">src/workspace.ts</li>
                <li className="px-2 py-1 text-zinc-400">src/routing.ts</li>
                <li className="px-2 py-1 text-zinc-400">mcp.config.json</li>
              </ul>
            </div>
            <div className="rounded-xl border border-white/10 bg-white/[0.03] p-3 sm:col-span-2">
              <div className="mb-2 flex items-center justify-between text-[11px] text-zinc-400">
                <span>Editor &amp; Integrated Terminal</span>
                <span className="font-mono">Ctrl+P</span>
              </div>
              <div className="rounded-lg bg-black/40 p-3 font-mono text-xs text-zinc-300">
                <div>$ ivo scan --pc</div>
                <div className="mt-1 text-emerald-400">✓ Found Claude Code, Copilot CLI, Ollama</div>
              </div>
            </div>
          </div>
        )}

        {activeTab === 'blub' && (
          <div className="space-y-3">
            <div className="max-w-md rounded-2xl border border-white/10 bg-[#6d5dfc]/15 px-4 py-3 text-sm text-zinc-200">
              Hi! I&apos;m Blub. I live right here in Ivo, so I work even offline. Ask me how
              anything in Ivo works, say &ldquo;show me around&rdquo; for a tour, or just talk to
              me.
            </div>
            <div className="flex justify-end">
              <span className="rounded-2xl bg-[#6d5dfc] px-4 py-2 text-xs font-medium text-white">
                What can you do?
              </span>
            </div>
          </div>
        )}

        {/* Interactive Preset Prompts + Live Response */}
        <div className="mt-6 space-y-3 border-t border-white/10 pt-4">
          <div className="flex flex-wrap gap-2">
            {PRESET_PROMPTS.map((item) => (
              <button
                key={item.id}
                type="button"
                onClick={() => setActivePromptId(item.id)}
                className={`rounded-lg border px-3 py-1.5 text-xs font-medium transition-colors ${
                  activePromptId === item.id
                    ? 'border-[#22d3ee]/60 bg-[#22d3ee]/15 text-white'
                    : 'border-white/10 bg-white/5 text-zinc-300 hover:bg-white/10'
                }`}
              >
                {item.label}
              </button>
            ))}
          </div>
          <div className="rounded-xl border border-white/10 bg-white/[0.03] px-4 py-3 text-left text-xs leading-relaxed text-zinc-200">
            <span className="mr-2 font-semibold text-[#22d3ee]">Ivo:</span>
            {activePrompt.reply}
          </div>
        </div>
      </div>
    </motion.div>
  );
}
