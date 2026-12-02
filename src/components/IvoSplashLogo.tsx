import { motion, useReducedMotion } from 'motion/react';

const FACETS = [
  { points: '128,8 22,128 128,128', fill: '#8467FF', x: -40, y: -35, rotate: -28, delay: 0.05 },
  { points: '22,128 128,248 128,128', fill: '#7155F5', x: -40, y: 35, rotate: 24, delay: 0.12 },
  { points: '128,8 234,128 128,128', fill: '#5ADBEE', x: 40, y: -35, rotate: 26, delay: 0.19 },
  { points: '234,128 128,248 128,128', fill: '#22D3EE', x: 40, y: 35, rotate: -22, delay: 0.26 },
] as const;

export default function IvoSplashLogo() {
  const shouldReduceMotion = useReducedMotion();

  return (
    <div className="mx-auto mb-6 inline-flex items-center gap-4">
      <svg
        width="56"
        height="56"
        viewBox="0 0 256 256"
        fill="none"
        aria-hidden="true"
        className="drop-shadow-[0_0_24px_rgba(34,211,238,0.45)]"
      >
        {FACETS.map((f) => (
          <motion.polygon
            key={f.fill}
            points={f.points}
            fill={f.fill}
            initial={
              shouldReduceMotion
                ? false
                : { opacity: 0, x: f.x, y: f.y, rotate: f.rotate }
            }
            animate={{ opacity: 1, x: 0, y: 0, rotate: 0 }}
            transition={{
              duration: 0.56,
              delay: f.delay,
              type: 'spring',
              stiffness: 220,
              damping: 18,
            }}
            style={{ transformOrigin: '128px 128px' }}
          />
        ))}
      </svg>

      <motion.span
        initial={shouldReduceMotion ? false : { opacity: 0, x: 14 }}
        animate={{ opacity: 1, x: 0 }}
        transition={{ duration: 0.45, delay: 0.45, ease: 'easeOut' }}
        className="text-3xl font-semibold tracking-tight text-[#F2F0FF]"
      >
        Ivo
      </motion.span>
    </div>
  );
}
