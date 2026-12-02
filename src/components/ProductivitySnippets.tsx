import { useState } from 'react';
import InteractiveTiltCard from './InteractiveTiltCard';
import {
  CheckCircle2,
  Inbox,
  StickyNote,
  Music,
  LayoutGrid,
  Play,
  Pause,
  Plus,
} from 'lucide-react';

export default function ProductivitySnippets() {
  // To-do snippet state
  const [todoTab, setTodoTab] = useState<'Today' | 'Next 7 days' | 'All'>('Today');
  const [todos, setTodos] = useState([
    { id: 1, text: 'Call mom tomorrow 6pm', tag: '!high #family', done: false },
    { id: 2, text: 'Ship Ivo v1.5 release notes', tag: '#dev ~Work', done: true },
  ]);

  // Notes snippet state
  const [note, setNote] = useState('Jot anything: ideas, links, a list for later. Saves as you type.');
  const wordCount = note.trim() ? note.trim().split(/\s+/).length : 0;

  // Desktop widgets state
  const [widgets, setWidgets] = useState({
    Blub: true,
    'Clock & weather': true,
    'Now playing': false,
    "Today's habits": true,
  });

  // Spotify snippet state
  const [playing, setPlaying] = useState(false);

  // Inbox filter state
  const [inboxFilter, setInboxFilter] = useState<'Everything' | 'Reminders' | 'Daily tasks'>('Everything');

  return (
    <div className="grid gap-5 md:grid-cols-2 lg:grid-cols-3">
      {/* 1. To-do Snippet */}
      <InteractiveTiltCard className="rounded-2xl p-6" delay={0}>
        <div className="flex items-center justify-between">
          <span className="inline-flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-emerald-400">
            <CheckCircle2 className="h-4 w-4" />
            To-do
          </span>
          <div className="flex gap-1 text-[11px]">
            {(['Today', 'Next 7 days', 'All'] as const).map((t) => (
              <button
                key={t}
                type="button"
                onClick={() => setTodoTab(t)}
                className={`rounded-md px-2 py-0.5 transition-colors ${
                  todoTab === t ? 'bg-[#5b4be6] text-white' : 'text-zinc-400 hover:text-white'
                }`}
              >
                {t}
              </button>
            ))}
          </div>
        </div>
        <ul className="mt-4 space-y-2">
          {todos.map((item) => (
            <li key={item.id}>
              <button
                type="button"
                onClick={() =>
                  setTodos((prev) =>
                    prev.map((x) => (x.id === item.id ? { ...x, done: !x.done } : x)),
                  )
                }
                className="flex w-full items-center justify-between rounded-xl border border-white/8 bg-white/[0.03] px-3 py-2 text-left text-xs transition-colors hover:bg-white/[0.06]"
              >
                <span className={item.done ? 'text-zinc-500 line-through' : 'text-zinc-200'}>
                  {item.text}
                </span>
                <span className="font-mono text-[10px] text-[#22d3ee]">{item.tag}</span>
              </button>
            </li>
          ))}
        </ul>
      </InteractiveTiltCard>

      {/* 2. Inbox Snippet */}
      <InteractiveTiltCard className="rounded-2xl p-6" delay={0.05}>
        <div className="flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-[#6d5dfc]">
          <Inbox className="h-4 w-4" />
          Inbox
        </div>
        <div className="mt-3 flex flex-wrap gap-1.5">
          {(['Everything', 'Reminders', 'Daily tasks'] as const).map((f) => (
            <button
              key={f}
              type="button"
              onClick={() => setInboxFilter(f)}
              className={`rounded-lg border px-2.5 py-1 text-[11px] font-medium transition-colors ${
                inboxFilter === f
                  ? 'border-[#6d5dfc] bg-[#6d5dfc]/20 text-white'
                  : 'border-white/10 bg-white/5 text-zinc-300 hover:bg-white/10'
              }`}
            >
              {f}
            </button>
          ))}
        </div>
        <div className="mt-4 rounded-xl border border-white/8 bg-black/30 p-3 text-xs text-zinc-300">
          {inboxFilter === 'Everything' && 'Morning briefing, reminders, and dev task results land here.'}
          {inboxFilter === 'Reminders' && '18:00 · Call mom (!high #family)'}
          {inboxFilter === 'Daily tasks' && '08:00 · AI Dev Digest & 3 motivating quotes'}
        </div>
      </InteractiveTiltCard>

      {/* 3. Notes Scratchpad Snippet */}
      <InteractiveTiltCard className="rounded-2xl p-6" delay={0.1}>
        <div className="flex items-center justify-between">
          <span className="inline-flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-amber-400">
            <StickyNote className="h-4 w-4" />
            Notes
          </span>
          <span className="text-[11px] text-zinc-400">{wordCount} words · saved</span>
        </div>
        <textarea
          value={note}
          onChange={(e) => setNote(e.target.value)}
          rows={3}
          aria-label="Try Ivo Notes scratchpad"
          className="mt-3 w-full resize-none rounded-xl border border-white/10 bg-black/30 p-3 text-xs text-zinc-200 focus:border-[#6d5dfc] focus:outline-none"
        />
      </InteractiveTiltCard>

      {/* 4. Desktop Widgets Snippet */}
      <InteractiveTiltCard className="rounded-2xl p-6" delay={0.15}>
        <div className="flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-sky-400">
          <LayoutGrid className="h-4 w-4" />
          Desktop Widgets
        </div>
        <p className="mt-1 text-xs text-zinc-400">Cards on your desktop, behind your windows.</p>
        <div className="mt-3 space-y-2">
          {Object.entries(widgets).map(([name, enabled]) => (
            <button
              key={name}
              type="button"
              onClick={() =>
                setWidgets((w) => ({ ...w, [name]: !w[name as keyof typeof w] }))
              }
              className="flex w-full items-center justify-between rounded-lg bg-white/[0.03] px-3 py-1.5 text-xs text-zinc-200 hover:bg-white/[0.06]"
            >
              <span>{name}</span>
              <span
                className={`h-4 w-7 rounded-full p-0.5 transition-colors ${
                  enabled ? 'bg-[#6d5dfc]' : 'bg-zinc-700'
                }`}
              >
                <span
                  className={`block h-3 w-3 rounded-full bg-white transition-transform ${
                    enabled ? 'translate-x-3' : 'translate-x-0'
                  }`}
                />
              </span>
            </button>
          ))}
        </div>
      </InteractiveTiltCard>

      {/* 5. Spotify Built-in Player Snippet */}
      <InteractiveTiltCard className="rounded-2xl p-6 lg:col-span-2" delay={0.2}>
        <div className="flex items-center justify-between">
          <span className="inline-flex items-center gap-2 text-xs font-semibold uppercase tracking-wider text-emerald-400">
            <Music className="h-4 w-4" />
            Built-in Spotify
          </span>
          <span className="text-[11px] text-zinc-400">Playlists · Liked songs · Queue</span>
        </div>
        <div className="mt-4 flex items-center justify-between rounded-xl border border-white/10 bg-black/35 p-4">
          <div>
            <div className="text-sm font-semibold text-white">
              {playing ? 'Playing Focus Mix' : 'Nothing playing'}
            </div>
            <div className="text-xs text-zinc-400">
              Control playback, queue, and volume without leaving Ivo.
            </div>
          </div>
          <button
            type="button"
            onClick={() => setPlaying((p) => !p)}
            aria-label={playing ? 'Pause Spotify' : 'Play Spotify'}
            className="inline-flex h-10 w-10 items-center justify-center rounded-full bg-white text-[#07070a] transition-transform hover:scale-105"
          >
            {playing ? <Pause className="h-4 w-4" /> : <Play className="h-4 w-4 translate-x-0.5" />}
          </button>
        </div>
      </InteractiveTiltCard>
    </div>
  );
}
